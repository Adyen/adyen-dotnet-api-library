using System.Text.Json;
using Adyen.Core.Options;
using Adyen.Management.Client;
using Adyen.Management.Extensions;
using Adyen.Management.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class ManagementSerializationTest
    {
        private readonly JsonSerializerOptions _options;

        public ManagementSerializationTest()
        {
            using IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureManagement((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options => options.Environment = AdyenEnvironment.Test);
                })
                .Build();
            _options = testHost.Services.GetRequiredService<JsonSerializerOptionsProvider>().Options;
        }

        [TestMethod]
        [DataRow("force-reboot", "ForceReboot")]
        [DataRow("install-android-app", "InstallAndroidApp")]
        [DataRow("install-android-certificate", "InstallAndroidCertificate")]
        [DataRow("uninstall-android-app", "UninstallAndroidApp")]
        [DataRow("uninstall-android-certificate", "UninstallAndroidCertificate")]
        public void Given_TerminalActionType_When_Deserialize_Then_SelectsMatchingDetails(string fixture, string type)
        {
            // Arrange
            string json = ManagementMocks.Read($"terminals/action-details-{fixture}.json");

            // Act
            var details = JsonSerializer.Deserialize<ScheduleTerminalActionsRequestActionDetails>(json, _options);

            // Assert
            var selected = new Dictionary<string, object>
            {
                ["ForceReboot"] = details.ForceRebootDetails,
                ["InstallAndroidApp"] = details.InstallAndroidAppDetails,
                ["InstallAndroidCertificate"] = details.InstallAndroidCertificateDetails,
                ["ReleaseUpdate"] = details.ReleaseUpdateDetails,
                ["UninstallAndroidApp"] = details.UninstallAndroidAppDetails,
                ["UninstallAndroidCertificate"] = details.UninstallAndroidCertificateDetails
            };
            foreach (var (name, value) in selected)
                Assert.AreEqual(name == type, value != null, name);
            ManagementAssert.Json(json, JsonSerializer.Serialize(details, _options));
        }

        [TestMethod]
        [DataRow("unknown-type")]
        [DataRow("missing-type")]
        public void Given_UnknownOrMissingTerminalActionType_When_Deserialize_Then_ReturnsNull(string fixture)
        {
            // Arrange
            string json = ManagementMocks.Read($"terminals/action-details-{fixture}.json");

            // Act
            var details = JsonSerializer.Deserialize<ScheduleTerminalActionsRequestActionDetails>(json, _options);

            // Assert
            Assert.IsNull(details);
        }

        [TestMethod]
        public void Given_UnknownLocalizedAddressScript_When_Deserialize_Then_EntryIsNullAndKnownEntryIsKept()
        {
            // Arrange
            string json = ManagementMocks.Read("stores/localized-address-unknown-script.json");

            // Act
            var information = JsonSerializer.Deserialize<LocalizedInformation>(json, _options);

            // Assert
            Assert.AreEqual(2, information.LocalizedAddress.Count);
            Assert.IsNull(information.LocalizedAddress[0]);
            var hani = information.LocalizedAddress[1].JapaneseLocalizedAddress;
            Assert.AreEqual(JapaneseLocalizedAddress.ScriptEnum.JaHani, hani.Script);
            Assert.AreEqual("東京", hani.Fields.City);
        }

        [TestMethod]
        public void Given_NullLocalizedAddressEntries_When_RoundTrip_Then_NullEntriesArePreserved()
        {
            // Arrange
            string json = ManagementMocks.Read("stores/localized-address-null-entries.json");

            // Act
            var information = JsonSerializer.Deserialize<LocalizedInformation>(json, _options);

            // Assert
            Assert.AreEqual(3, information.LocalizedAddress.Count);
            Assert.IsNull(information.LocalizedAddress[0]);
            Assert.AreEqual("東京", information.LocalizedAddress[1].JapaneseLocalizedAddress.Fields.City);
            Assert.IsNull(information.LocalizedAddress[2]);
            ManagementAssert.Json(json, JsonSerializer.Serialize(information, _options));
        }

        [TestMethod]
        public void Given_EnumValuesNotUsedByServiceTests_When_Serialize_Then_UseApiLiterals()
        {
            AssertLiterals(
                (DonationCampaignStatus.Inactive, "inactive"),
                (DonationCampaignStatus.Ended, "ended"),
                (SplitConfigurationRule.CardUsageTypeEnum.ANY, "ANY"));
        }

        [TestMethod]
        public void Given_ThemeWithUnknownFields_When_RoundTrip_Then_UnknownFieldsAreDropped()
        {
            // Arrange
            string json = ManagementMocks.Read("terminal-themes/theme-with-unknown-fields.json");

            // Act
            var theme = JsonSerializer.Deserialize<ThemeWithAssetDetails>(json, _options);

            // Assert
            Assert.AreEqual(ThemeMode.Dark, theme.Mode);
            ManagementAssert.Json(ManagementMocks.Read("terminal-themes/theme-with-assets.json"), JsonSerializer.Serialize(theme, _options));
        }

        [TestMethod]
        [DataRow("client-certificates/error-empty.json")]
        [DataRow("stores/localized-information-empty.json")]
        [DataRow("donation-campaigns/nonprofits-empty.json")]
        public void Given_EmptyOrNestedValues_When_RoundTrip_Then_ShapeIsPreserved(string fixture)
        {
            // Arrange
            string json = ManagementMocks.Read(fixture);
            Type type = fixture switch
            {
                "stores/localized-information-empty.json" => typeof(LocalizedInformation),
                "donation-campaigns/nonprofits-empty.json" => typeof(ListNonprofitsResponse),
                _ => typeof(DefaultErrorResponseEntity)
            };

            // Act
            object model = JsonSerializer.Deserialize(json, type, _options);

            // Assert
            ManagementAssert.Json(json, JsonSerializer.Serialize(model, type, _options));
        }

        [TestMethod]
        public void Given_NoValuesSet_When_SerializeTerminalSettings_Then_EmptyObjectIsWritten()
        {
            ManagementAssert.EmptyObject(JsonSerializer.Serialize(new TerminalSettings(), _options));
        }

        private void AssertLiterals(params (object Value, string Literal)[] cases)
        {
            foreach (var (value, literal) in cases)
            {
                var type = value.GetType();
                string serialized = JsonSerializer.Serialize(value, type, _options);
                Assert.AreEqual(literal, JsonSerializer.Deserialize<string>(serialized), type.Name);
                Assert.AreEqual(value, JsonSerializer.Deserialize(serialized, type, _options), type.Name + " " + literal);
            }
        }
    }
}

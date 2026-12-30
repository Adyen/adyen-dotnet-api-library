using System.Net;
using Adyen.Core.Client;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    using Payment = Adyen.Management.Models.Payment;

    [TestClass]
    public class TerminalSettingsServiceTest
    {
        private const string CompanyPath = "/v3/companies/company%2F1/terminalSettings";
        private const string MerchantPath = "/v3/merchants/merchant%2F1/terminalSettings";
        private const string StorePath = "/v3/stores/store%2F1/terminalSettings";
        private const string StoreReferencePath = "/v3/merchants/merchant%2F1/stores/store%2F1/terminalSettings";
        private const string TerminalPath = "/v3/terminals/terminal%2F1/terminalSettings";

        private static string NewSettingsJson => Mock("new-settings-fields.json");
        private static string NullableSettingsJson => Mock("nullable-settings-fields.json");
        private static string PaymentSettingsJson => Mock("payment-settings.json");

        private static string Mock(string name) => ManagementMocks.Read("terminal-settings/" + name);

        [TestMethod]
        public async Task Given_NewTerminalSettingsFields_When_Update_Then_SendsAndReturnsFields()
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, NewSettingsJson);
            var service = mock.Service<ITerminalSettingsMerchantLevelService>();

            // Act
            var response = await service.UpdateTerminalSettingsAsync("merchant/1", NewSettings());

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, MerchantPath, NewSettingsJson);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var settings));
            Assert.AreEqual(180, settings.Hardware.MaintenanceInterval);
            Assert.IsFalse(settings.Hardware.Accessibility.ShowAccessibilityButton);
            Assert.IsNull(settings.Hardware.Volume.Error);
            Assert.AreEqual(ReceiptOptions.HeaderLine2FormatEnum.Emphasis, settings.ReceiptOptions.HeaderLine2Format);
            Assert.AreEqual("", settings.Connectivity.Sim2Apn);
            Assert.IsTrue(settings.SkipTipConfirmationOnTerminal);
            ManagementAssert.Json(NewSettingsJson, mock.Serialize(settings));
        }

        [TestMethod]
        public async Task Given_NullableTerminalSettingsFields_When_Get_Then_NullsArePreserved()
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, NullableSettingsJson);
            var service = mock.Service<ITerminalSettingsMerchantLevelService>();

            // Act
            var response = await service.GetTerminalSettingsAsync("merchant/1");

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, MerchantPath);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var settings));
            Assert.IsNull(settings.Hardware.Accessibility);
            Assert.IsNull(settings.Hardware.Volume);
            Assert.IsNull(settings.Connectivity.Sim2Apn);
            Assert.IsNull(settings.Passcodes.ScreenLockEnabled);
            Assert.IsNull(settings.ReceiptOptions.HeaderLine1Format);
            Assert.IsNull(settings.Standalone.ShowMerchantReference);
            ManagementAssert.Json(NullableSettingsJson, mock.Serialize(settings));
        }

        [TestMethod]
        public async Task Given_NestedExplicitNulls_When_Update_Then_NullsAreSentAndReturned()
        {
            // Arrange
            string json = Mock("nested-explicit-nulls.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, json);
            var service = mock.Service<ITerminalSettingsMerchantLevelService>();
            var request = new TerminalSettings
            {
                Hardware = new Hardware
                {
                    Accessibility = new Accessibility { ShowAccessibilityButton = null, SupportAccessibility = null },
                    Volume = new Volume { Contactless = null, Normal = null }
                }
            };

            // Act
            var response = await service.UpdateTerminalSettingsAsync("merchant/1", request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, MerchantPath, json);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var settings));
            Assert.IsNotNull(settings.Hardware.Accessibility);
            Assert.IsNull(settings.Hardware.Accessibility.ShowAccessibilityButton);
            Assert.IsNull(settings.Hardware.Accessibility.SupportAccessibility);
            Assert.IsNotNull(settings.Hardware.Volume);
            Assert.IsNull(settings.Hardware.Volume.Contactless);
            Assert.IsNull(settings.Hardware.Volume.Normal);
            ManagementAssert.Json(json, mock.Serialize(settings));
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        [DataRow(StorePath)]
        [DataRow(StoreReferencePath)]
        [DataRow(TerminalPath)]
        public async Task Given_PaymentSettings_When_Get_Then_ReturnsPaymentSettings(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, PaymentSettingsJson);

            // Act
            IOk<TerminalSettings> response = path switch
            {
                CompanyPath => await mock.Service<ITerminalSettingsCompanyLevelService>().GetTerminalSettingsAsync("company/1"),
                MerchantPath => await mock.Service<ITerminalSettingsMerchantLevelService>().GetTerminalSettingsAsync("merchant/1"),
                StorePath => await mock.Service<ITerminalSettingsStoreLevelService>().GetTerminalSettingsByStoreIdAsync("store/1"),
                StoreReferencePath => await mock.Service<ITerminalSettingsStoreLevelService>().GetTerminalSettingsAsync("merchant/1", "store/1"),
                TerminalPath => await mock.Service<ITerminalSettingsTerminalLevelService>().GetTerminalSettingsAsync("terminal/1"),
                _ => throw new ArgumentOutOfRangeException(nameof(path))
            };

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, path);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var settings));
            var payment = settings.Payment;
            Assert.AreEqual(999999999, payment.ManualKeyEntry.MaxAmount);
            Assert.IsFalse(payment.PreAuthorization.Enabled);
            CollectionAssert.AreEqual(
                new[] { PreAuthorization.ExcludedFundingSourcesEnum.Debit, PreAuthorization.ExcludedFundingSourcesEnum.Prepaid },
                payment.PreAuthorization.ExcludedFundingSources);
            Assert.AreEqual(0L, payment.TransactionLimits.MinAmount);
            Assert.AreEqual(999999999L, payment.TransactionLimits.MaxAmount);
            ManagementAssert.Json(PaymentSettingsJson, mock.Serialize(settings));
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        [DataRow(StorePath)]
        [DataRow(StoreReferencePath)]
        [DataRow(TerminalPath)]
        public async Task Given_PaymentSettings_When_Update_Then_SendsPaymentSettings(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, PaymentSettingsJson);
            var settings = new TerminalSettings
            {
                Payment = new Payment
                {
                    ContactlessCurrency = "EUR",
                    HideMinorUnitsInCurrencies = new List<string> { "JPY" },
                    PreferredAlternativePaymentMethod = "twint_pos",
                    ManualKeyEntry = new ManualKeyEntry { MaxAmount = 999999999 },
                    PreAuthorization = new PreAuthorization
                    {
                        Enabled = false,
                        ExcludedFundingSources = new List<PreAuthorization.ExcludedFundingSourcesEnum>
                        {
                            PreAuthorization.ExcludedFundingSourcesEnum.Debit,
                            PreAuthorization.ExcludedFundingSourcesEnum.Prepaid
                        }
                    },
                    TransactionLimits = new TransactionLimits { MinAmount = 0, MaxAmount = 999999999 }
                }
            };

            // Act
            IOk<TerminalSettings> response = path switch
            {
                CompanyPath => await mock.Service<ITerminalSettingsCompanyLevelService>().UpdateTerminalSettingsAsync("company/1", settings),
                MerchantPath => await mock.Service<ITerminalSettingsMerchantLevelService>().UpdateTerminalSettingsAsync("merchant/1", settings),
                StorePath => await mock.Service<ITerminalSettingsStoreLevelService>().UpdateTerminalSettingsByStoreIdAsync("store/1", settings),
                StoreReferencePath => await mock.Service<ITerminalSettingsStoreLevelService>().UpdateTerminalSettingsAsync("merchant/1", "store/1", settings),
                TerminalPath => await mock.Service<ITerminalSettingsTerminalLevelService>().UpdateTerminalSettingsAsync("terminal/1", settings),
                _ => throw new ArgumentOutOfRangeException(nameof(path))
            };

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, path, PaymentSettingsJson);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            ManagementAssert.Json(PaymentSettingsJson, mock.Serialize(result));
        }

        [TestMethod]
        [DataRow("null-settings")]
        [DataRow("null-fields")]
        [DataRow("empty-settings")]
        [DataRow("empty-exclusions")]
        [DataRow("debit")]
        [DataRow("prepaid")]
        [DataRow("omitted")]
        public async Task Given_PaymentSettingsReset_When_Update_Then_SendsExactPatch(string resetCase)
        {
            // Arrange
            string expectedJson = Mock($"payment-reset-{resetCase}.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, expectedJson);
            var service = mock.Service<ITerminalSettingsMerchantLevelService>();
            var settings = new TerminalSettings { Payment = ResetPayment(resetCase) };

            // Act
            var response = await service.UpdateTerminalSettingsAsync("merchant/1", settings);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, MerchantPath, expectedJson);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            ManagementAssert.Json(expectedJson, mock.Serialize(result));
        }

        private static Payment ResetPayment(string resetCase)
        {
            switch (resetCase)
            {
                case "null-settings":
                    return new Payment { ManualKeyEntry = null, PreAuthorization = null, TransactionLimits = null };
                case "null-fields":
                    return new Payment
                    {
                        ManualKeyEntry = new ManualKeyEntry { MaxAmount = null },
                        PreAuthorization = new PreAuthorization { Enabled = null, ExcludedFundingSources = null },
                        TransactionLimits = new TransactionLimits { MinAmount = null, MaxAmount = null }
                    };
                case "empty-settings":
                    return new Payment { ManualKeyEntry = new ManualKeyEntry(), PreAuthorization = new PreAuthorization(), TransactionLimits = new TransactionLimits() };
                case "empty-exclusions":
                    return new Payment
                    {
                        PreAuthorization = new PreAuthorization { Enabled = true, ExcludedFundingSources = new List<PreAuthorization.ExcludedFundingSourcesEnum>() }
                    };
                case "debit":
                    return new Payment
                    {
                        PreAuthorization = new PreAuthorization
                        {
                            ExcludedFundingSources = new List<PreAuthorization.ExcludedFundingSourcesEnum> { PreAuthorization.ExcludedFundingSourcesEnum.Debit }
                        }
                    };
                case "prepaid":
                    return new Payment
                    {
                        PreAuthorization = new PreAuthorization
                        {
                            ExcludedFundingSources = new List<PreAuthorization.ExcludedFundingSourcesEnum> { PreAuthorization.ExcludedFundingSourcesEnum.Prepaid }
                        }
                    };
                case "omitted":
                    return new Payment();
                default:
                    throw new ArgumentOutOfRangeException(nameof(resetCase));
            }
        }

        private static TerminalSettings NewSettings() => new TerminalSettings
        {
            Hardware = new Hardware
            {
                Accessibility = new Accessibility { ShowAccessibilityButton = false, SupportAccessibility = true },
                MaintenanceInterval = 180,
                Volume = new Volume { Contactless = 25, Error = null, Normal = 80 }
            },
            Connectivity = new Connectivity { Sim2Apn = "" },
            Passcodes = new Passcodes { ScreenLockEnabled = false },
            Payment = new Payment { PreferredAlternativePaymentMethod = "twint_pos" },
            ReceiptOptions = new ReceiptOptions
            {
                HeaderLine1Format = ReceiptOptions.HeaderLine1FormatEnum.Normal,
                HeaderLine2Format = ReceiptOptions.HeaderLine2FormatEnum.Emphasis
            },
            Standalone = new Standalone { MerchantReference = "", ShowMerchantReference = false, ShowStandalonePaymentButton = true },
            ShowCalculatedPercentageTippingAmount = false,
            SkipTipConfirmationOnTerminal = true,
            Surcharge = new Surcharge { DisclosureOnPresentCard = false }
        };
    }
}

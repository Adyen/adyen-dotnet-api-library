using Adyen.Core.Options;
using Adyen.LegalEntityManagement.Client;
using Adyen.LegalEntityManagement.Extensions;
using Adyen.LegalEntityManagement.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;

namespace Adyen.Test.LegalEntityManagement
{
    [TestClass]
    public class NullableSerializationTest
    {
        private readonly JsonSerializerOptionsProvider _jsonSerializerOptionsProvider;

        public NullableSerializationTest()
        {
            using IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureLegalEntityManagement((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                    });
                })
                .Build();
            _jsonSerializerOptionsProvider = testHost.Services.GetRequiredService<JsonSerializerOptionsProvider>();
        }

        [TestMethod]
        public void Given_NullableBool_When_SetToNull_Then_NullIsWritten()
        {
            var trust = new Trust { DoingBusinessAsAbsent = null };
            string json = JsonSerializer.Serialize(trust, _jsonSerializerOptionsProvider.Options);
            StringAssert.Contains(json, "\"doingBusinessAsAbsent\":null");
        }

        [TestMethod]
        public void Given_NullableBool_When_SetToValue_Then_ValueIsWritten()
        {
            var trust = new Trust { DoingBusinessAsAbsent = true };
            string json = JsonSerializer.Serialize(trust, _jsonSerializerOptionsProvider.Options);
            StringAssert.Contains(json, "\"doingBusinessAsAbsent\":true");
        }

        [TestMethod]
        public void Given_NullableBool_When_NeverSet_Then_FieldIsOmitted()
        {
            var trust = new Trust();
            string json = JsonSerializer.Serialize(trust, _jsonSerializerOptionsProvider.Options);
            Assert.IsFalse(json.Contains("doingBusinessAsAbsent"), json);
        }
    }
}

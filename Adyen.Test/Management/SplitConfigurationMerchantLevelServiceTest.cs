using System.Net;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class SplitConfigurationMerchantLevelServiceTest
    {
        private const string SplitConfigurationsPath = "/v3/merchants/merchant%2F1/splitConfigurations";

        private static string Mock(string name) => ManagementMocks.Read("split-configurations/" + name);

        [TestMethod]
        public async Task Given_CommercialCardRuleWithZeroDcc_When_CreateSplitConfiguration_Then_SendsRuleAndZeroValues()
        {
            // Arrange
            string responseJson = Mock("create-response.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, responseJson);
            var service = mock.Service<ISplitConfigurationMerchantLevelService>();
            var request = new SplitConfiguration
            {
                Description = "Commercial cards",
                Rules = new List<SplitConfigurationRule>
                {
                    new SplitConfigurationRule
                    {
                        CardUsageType = SplitConfigurationRule.CardUsageTypeEnum.Commercial,
                        Currency = "EUR",
                        FundingSource = SplitConfigurationRule.FundingSourceEnum.Credit,
                        PaymentMethod = "visa",
                        ShopperInteraction = SplitConfigurationRule.ShopperInteractionEnum.POS,
                        SplitLogic = new SplitConfigurationLogic
                        {
                            Commission = new Commission { FixedAmount = 0 },
                            Dcc = new SplitDcc { AccountHolderPercentage = 0 }
                        }
                    }
                }
            };

            // Act
            var response = await service.CreateSplitConfigurationAsync("merchant/1", request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, SplitConfigurationsPath, Mock("create-request.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var configuration));
            var rule = configuration.Rules[0];
            Assert.AreEqual(SplitConfigurationRule.CardUsageTypeEnum.Commercial, rule.CardUsageType);
            Assert.AreEqual(0L, rule.SplitLogic.Commission.FixedAmount);
            Assert.AreEqual(0L, rule.SplitLogic.Dcc.AccountHolderPercentage);
            ManagementAssert.Json(responseJson, mock.Serialize(configuration));
        }

        [TestMethod]
        public async Task Given_ConsumerCardUsage_When_UpdateSplitConditions_Then_SendsOnlyCardUsageType()
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, Mock("split-configuration.json"));
            var service = mock.Service<ISplitConfigurationMerchantLevelService>();

            // Act
            var response = await service.UpdateSplitConditionsAsync("merchant/1", "split/1", "rule/1",
                new UpdateSplitConfigurationRuleRequest { CardUsageType = UpdateSplitConfigurationRuleRequest.CardUsageTypeEnum.Consumer });

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch,
                SplitConfigurationsPath + "/split%2F1/rules/rule%2F1", Mock("update-conditions-request.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var configuration));
            Assert.AreEqual("split/1", configuration.SplitConfigurationId);
        }

        [TestMethod]
        public async Task Given_ZeroCommissionAndDcc_When_UpdateSplitLogic_Then_ZeroValuesAreSent()
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, Mock("split-configuration.json"));
            var service = mock.Service<ISplitConfigurationMerchantLevelService>();
            var request = new UpdateSplitConfigurationLogicRequest
            {
                Commission = new Commission { FixedAmount = 0 },
                Dcc = new SplitDcc { AccountHolderPercentage = 0 }
            };

            // Act
            var response = await service.UpdateSplitLogicAsync("merchant/1", "split/1", "rule/1", "logic/1", request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch,
                SplitConfigurationsPath + "/split%2F1/rules/rule%2F1/splitLogic/logic%2F1", Mock("update-logic-request.json"));
            Assert.IsTrue(response.IsOk);
        }
    }
}

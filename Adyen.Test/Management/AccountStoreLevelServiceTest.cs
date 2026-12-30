using System.Net;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class AccountStoreLevelServiceTest
    {
        private static string Mock(string name) => ManagementMocks.Read("stores/" + name);

        [TestMethod]
        public async Task Given_JapaneseLocalizedInformation_When_CreateStoreByMerchantId_Then_SendsAndReturnsScripts()
        {
            // Arrange
            string storeJson = Mock("store-japanese.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, storeJson);
            var service = mock.Service<IAccountStoreLevelService>();
            var request = new StoreCreationRequest
            {
                Address = new StoreLocation { Country = "JP" },
                Description = "Tokyo store",
                PhoneNumber = "+81312345678",
                ShopperStatement = "TOKYO STORE",
                LocalizedInformation = new LocalizedInformation
                {
                    LocalStoreName = new List<LocalStoreName>
                    {
                        new LocalStoreName { Script = "ja-Kana", Value = "ﾄｳｷｮｳ" },
                        new LocalStoreName { Script = "ja-Hani", Value = "東京" }
                    },
                    LocalizedAddress = new List<LocalizedInformationLocalizedAddressInner>
                    {
                        new LocalizedInformationLocalizedAddressInner(new JapaneseLocalizedAddress
                        {
                            Script = JapaneseLocalizedAddress.ScriptEnum.JaKana,
                            Fields = new JapaneseLocalizedAddressFields
                            {
                                Building = "", City = "ﾄｳｷｮｳ", District = "ﾁﾖﾀﾞ", Line1 = "1-1", PostalCode = "1000001", Prefecture = "ﾄｳｷｮｳ"
                            }
                        }),
                        new LocalizedInformationLocalizedAddressInner(new JapaneseLocalizedAddress
                        {
                            Script = JapaneseLocalizedAddress.ScriptEnum.JaHani,
                            Fields = new JapaneseLocalizedAddressFields { City = "東京", Line1 = "1-1", Prefecture = "東京" }
                        })
                    },
                    LocalShopperStatement = new List<LocalShopperStatement>()
                }
            };

            // Act
            var response = await service.CreateStoreByMerchantIdAsync("merchant/1", request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, "/v3/merchants/merchant%2F1/stores", Mock("create-store-japanese-request.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var store));
            var kana = store.LocalizedInformation.LocalizedAddress[0].JapaneseLocalizedAddress;
            Assert.AreEqual(JapaneseLocalizedAddress.ScriptEnum.JaKana, kana.Script);
            Assert.AreEqual("ﾁﾖﾀﾞ", kana.Fields.District);
            Assert.AreEqual("東京", store.LocalizedInformation.LocalizedAddress[1].JapaneseLocalizedAddress.Fields.City);
            Assert.AreEqual(0, store.LocalizedInformation.LocalShopperStatement.Count);
            ManagementAssert.Json(storeJson, mock.Serialize(store));
        }
    }
}

using System.Net;
using System.Text.Json;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class PaymentMethodsMerchantLevelServiceTest
    {
        private const string MerchantId = "merchant/1";
        private const string PaymentMethodId = "payment/1";
        private const string SettingsPath = "/v3/merchants/merchant%2F1/paymentMethodSettings";
        private const string PaymentMethodPath = SettingsPath + "/payment%2F1";

        private static string Mock(string name, params (string Name, string Value)[] tokens) =>
            ManagementMocks.Read("payment-methods/" + name, tokens);

        #region US debit networks

        [TestMethod]
        [DataRow("accel", null)]
        [DataRow("accel", "pos")]
        [DataRow("accel", "billpay")]
        [DataRow("accel", "ecom")]
        [DataRow("nyce", null)]
        [DataRow("nyce", "pos")]
        [DataRow("nyce", "billpay")]
        [DataRow("nyce", "ecom")]
        [DataRow("pulse", null)]
        [DataRow("pulse", "pos")]
        [DataRow("pulse", "billpay")]
        [DataRow("pulse", "ecom")]
        [DataRow("star", null)]
        [DataRow("star", "pos")]
        [DataRow("star", "billpay")]
        [DataRow("star", "ecom")]
        public async Task Given_UsDebitNetwork_When_RequestPaymentMethod_Then_ProcessingTypeIsOptional(string network, string processingType)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, Mock("payment-method.json", ("type", network)));
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();
            string expectedBody = processingType == null
                ? Mock("us-debit-request.json", ("network", network))
                : Mock("us-debit-request-with-processing-type.json", ("network", network), ("processingType", processingType));

            // Act
            var response = await service.RequestPaymentMethodAsync(MerchantId, UsDebitSetup(network, processingType));

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, SettingsPath, expectedBody);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var paymentMethod));
            Assert.AreEqual("payment/1", paymentMethod.Id);
            Assert.AreEqual(network, paymentMethod.Type);
        }

        private static PaymentMethodSetupInfo UsDebitSetup(string network, string processingType) => network switch
        {
            "accel" => new PaymentMethodSetupInfo
            {
                Type = PaymentMethodSetupInfo.TypeEnum.Accel,
                Accel = processingType == null ? new AccelInfo() : new AccelInfo { ProcessingType = AccelInfo.ProcessingTypeEnum.FromStringOrDefault(processingType) }
            },
            "nyce" => new PaymentMethodSetupInfo
            {
                Type = PaymentMethodSetupInfo.TypeEnum.Nyce,
                Nyce = processingType == null ? new NyceInfo() : new NyceInfo { ProcessingType = NyceInfo.ProcessingTypeEnum.FromStringOrDefault(processingType) }
            },
            "pulse" => new PaymentMethodSetupInfo
            {
                Type = PaymentMethodSetupInfo.TypeEnum.Pulse,
                Pulse = processingType == null ? new PulseInfo() : new PulseInfo { ProcessingType = PulseInfo.ProcessingTypeEnum.FromStringOrDefault(processingType) }
            },
            "star" => new PaymentMethodSetupInfo
            {
                Type = PaymentMethodSetupInfo.TypeEnum.Star,
                Star = processingType == null ? new StarInfo() : new StarInfo { ProcessingType = StarInfo.ProcessingTypeEnum.FromStringOrDefault(processingType) }
            },
            _ => throw new ArgumentOutOfRangeException(nameof(network))
        };

        #endregion

        #region Additional payment methods

        [TestMethod]
        [DataRow("ancv")]
        [DataRow("boncard")]
        [DataRow("ebt")]
        [DataRow("pix")]
        [DataRow("paybybank-plaid-ca")]
        [DataRow("carnet")]
        [DataRow("alipay-plus-truemoney")]
        [DataRow("cashapp")]
        [DataRow("directdebit-au")]
        [DataRow("wero")]
        public async Task Given_AdditionalPaymentMethod_When_RequestPaymentMethod_Then_SendsExactWireFields(string name)
        {
            // Arrange
            (PaymentMethodSetupInfo setup, string type) = AdditionalSetup(name);
            string responseBody = Mock("payment-method.json", ("type", type));
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, responseBody);
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.RequestPaymentMethodAsync(MerchantId, setup);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, SettingsPath, Mock($"request-{name}.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var paymentMethod));
            Assert.AreEqual(type, paymentMethod.Type);
        }

        // TransactionDescriptionInfo applies the API default type "dynamic" when none is set, so it is always sent.
        private static (PaymentMethodSetupInfo Setup, string Type) AdditionalSetup(string name)
        {
            var tdi = new TransactionDescriptionInfo { DoingBusinessAsName = "Test store" };
            return name switch
            {
                "ancv" => (new PaymentMethodSetupInfo { Type = PaymentMethodSetupInfo.TypeEnum.Ancv, Ancv = new AncvInfo { ShopId = "shop-1" } }, "ancv"),
                "boncard" => (new PaymentMethodSetupInfo { Type = PaymentMethodSetupInfo.TypeEnum.Boncard, Boncard = new BoncardInfo { TerminalId = "terminal-1" } }, "boncard"),
                "ebt" => (new PaymentMethodSetupInfo { Type = PaymentMethodSetupInfo.TypeEnum.Ebt, Ebt = new EbtInfo { FnaNumber = "1234567" } }, "ebt"),
                "pix" => (new PaymentMethodSetupInfo { Type = PaymentMethodSetupInfo.TypeEnum.Pix, Pix = new PixInfo { AllowPayByBank = false, AllowRecurring = true } }, "pix"),
                "paybybank-plaid-ca" => (new PaymentMethodSetupInfo
                    {
                        Type = PaymentMethodSetupInfo.TypeEnum.PaybybankPlaidCa,
                        PaybybankPlaidCa = new PayByBankPlaidInfo { TransactionDescription = tdi }
                    }, "paybybank_plaid_ca"),
                "carnet" => (new PaymentMethodSetupInfo
                    {
                        Type = PaymentMethodSetupInfo.TypeEnum.Carnet,
                        Carnet = new CarnetInfo { AddMccAcronym = false, TransactionDescription = tdi }
                    }, "carnet"),
                "alipay-plus-truemoney" => (new PaymentMethodSetupInfo
                    {
                        Type = PaymentMethodSetupInfo.TypeEnum.AlipayPlusTruemoney,
                        AlipayPlus = new AlipayPlusInfo { BranchName = "Test branch", MerchantMobileAppName = "", ProductServiceDescription = "Books", SettlementCurrencyCode = "THB" }
                    }, "alipay_plus_truemoney"),
                "cashapp" => (new PaymentMethodSetupInfo { Type = PaymentMethodSetupInfo.TypeEnum.Cashapp }, "cashapp"),
                "directdebit-au" => (new PaymentMethodSetupInfo { Type = PaymentMethodSetupInfo.TypeEnum.DirectdebitAU }, "directdebit_AU"),
                "wero" => (new PaymentMethodSetupInfo { Type = PaymentMethodSetupInfo.TypeEnum.Wero }, "wero"),
                _ => throw new ArgumentOutOfRangeException(nameof(name))
            };
        }

        [TestMethod]
        [DataRow("boncard", "boncard")]
        [DataRow("cashapp", "cashapp")]
        [DataRow("ebt", "ebt")]
        [DataRow("paybybank-plaid-ca", "paybybank_plaid_ca")]
        public async Task Given_AdditionalPaymentMethod_When_UpdatePaymentMethod_Then_SendsExactWireFields(string name, string type)
        {
            // Arrange
            UpdatePaymentMethodInfo update = name switch
            {
                "boncard" => new UpdatePaymentMethodInfo { Boncard = new BoncardUpdateInfo { TerminalId = "terminal-2" } },
                "cashapp" => new UpdatePaymentMethodInfo { Cashapp = new CashAppUpdateInfo { LogoUrl = "https://example.com/logo.png", MerchantName = "" } },
                "ebt" => new UpdatePaymentMethodInfo { Ebt = new EbtUpdateInfo { FnaNumber = "7654321" } },
                "paybybank-plaid-ca" => new UpdatePaymentMethodInfo
                {
                    PaybybankPlaidCa = new PayByBankPlaidUpdateInfo { TransactionDescription = new TransactionDescriptionInfo { DoingBusinessAsName = "Updated store" } }
                },
                _ => throw new ArgumentOutOfRangeException(nameof(name))
            };
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, Mock("payment-method.json", ("type", type)));
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.UpdatePaymentMethodAsync(MerchantId, PaymentMethodId, update);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, PaymentMethodPath, Mock($"update-{name}.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var paymentMethod));
            Assert.AreEqual(type, paymentMethod.Type);
        }

        [TestMethod]
        public async Task Given_PaymentMethodWithAdditions_When_GetPaymentMethodDetails_Then_MapsNewResponseStructures()
        {
            // Arrange
            string responseBody = Mock("payment-method-with-additions.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, responseBody);
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.GetPaymentMethodDetailsAsync(MerchantId, PaymentMethodId);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, PaymentMethodPath);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var paymentMethod));
            ManagementAssert.Json(responseBody, mock.Serialize(paymentMethod));
            Assert.AreEqual("shop-1", paymentMethod.Ancv.ShopId);
            Assert.AreEqual("terminal-1", paymentMethod.Boncard.TerminalId);
            Assert.AreEqual("1234567", paymentMethod.Ebt.FnaNumber);
            Assert.AreEqual(false, paymentMethod.Pix.AllowPayByBank);
            Assert.AreEqual("Test store", paymentMethod.PaybybankPlaidCa.TransactionDescription.DoingBusinessAsName);
            Assert.IsFalse(paymentMethod.AssociatedPaymentMethods[0].Enabled);
            Assert.AreEqual("associated-1", paymentMethod.AssociatedPaymentMethods[0].Id);
        }

        [TestMethod]
        public async Task Given_PaymentMethodsWithAdditions_When_GetAllPaymentMethods_Then_MapsAllEightNewErrorTypes()
        {
            // Arrange
            string body = Mock("list-with-additions.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, body);
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.GetAllPaymentMethodsAsync(MerchantId, pageSize: 10, pageNumber: 2);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, SettingsPath);
            Assert.AreEqual("10", request.Query["pageSize"]);
            Assert.AreEqual("2", request.Query["pageNumber"]);
            Assert.AreEqual(2, request.Query.Count);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            ManagementAssert.Json(body, mock.Serialize(result));
            CollectionAssert.AreEqual(
                new[]
                {
                    PaymentMethodResponse.TypesWithErrorsEnum.Ancv, PaymentMethodResponse.TypesWithErrorsEnum.Boncard,
                    PaymentMethodResponse.TypesWithErrorsEnum.Cashapp, PaymentMethodResponse.TypesWithErrorsEnum.DirectdebitAU,
                    PaymentMethodResponse.TypesWithErrorsEnum.Ebt, PaymentMethodResponse.TypesWithErrorsEnum.PaybybankPlaidCa,
                    PaymentMethodResponse.TypesWithErrorsEnum.Pix, PaymentMethodResponse.TypesWithErrorsEnum.Wero
                },
                result.TypesWithErrors);
        }

        #endregion

        #region Response information contracts

        [TestMethod]
        [DataRow("omitted")]
        [DataRow("empty")]
        [DataRow("populated")]
        public async Task Given_ResponseInformation_When_GetDetails_Then_MapsWireUnchanged(string label)
        {
            // Arrange
            string wire = Mock($"response-infos-{label}.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, wire);
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.GetPaymentMethodDetailsAsync(MerchantId, PaymentMethodId);

            // Assert
            Assert.IsTrue(response.TryDeserializeOkResponse(out var detail));
            ManagementAssert.Json(wire, mock.Serialize(detail));
            if (label == "populated")
            {
                Assert.AreEqual(AccelResponseInfo.ProcessingTypeEnum.Pos, detail.Accel.ProcessingType);
                Assert.AreEqual(ValuelinkResponseInfo.PinSupportEnum.PIN, detail.Valuelink.PinSupport);
                Assert.AreEqual(false, detail.Paypal.DirectCapture);
            }
        }

        [TestMethod]
        [DataRow("omitted")]
        [DataRow("empty")]
        [DataRow("populated")]
        public async Task Given_ResponseInformation_When_List_Then_PreservesPaymentMethod(string label)
        {
            // Arrange
            string wire = Mock($"response-infos-{label}.json");
            string listBody = $$"""{"data":[{{wire}}],"itemsTotal":1,"pagesTotal":1}""";
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, listBody);
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.GetAllPaymentMethodsAsync(MerchantId);

            // Assert
            ManagementAssert.NoQuery(mock.SingleRequest());
            Assert.IsTrue(response.TryDeserializeOkResponse(out var list));
            Assert.AreEqual(1, list.ItemsTotal);
            Assert.AreEqual(1, list.PagesTotal);
            ManagementAssert.Json(wire, mock.Serialize(list.Data.Single()));
        }

        [TestMethod]
        [DataRow("itemsTotal")]
        [DataRow("pagesTotal")]
        public async Task Given_NullPaginationTotal_When_List_Then_DeserializationFails(string field)
        {
            // Arrange
            string body = """{"data":[],"itemsTotal":1,"pagesTotal":1}""".Replace($"\"{field}\":1", $"\"{field}\":null");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, body);
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.GetAllPaymentMethodsAsync(MerchantId);

            // Assert
            ManagementAssert.NoQuery(mock.SingleRequest());
            Assert.IsFalse(response.TryDeserializeOkResponse(out var result));
            Assert.IsNull(result);
            var exception = Assert.ThrowsExactly<JsonException>(() => response.Ok());
            StringAssert.Contains(exception.Message, $"Property '{field}' on 'PaymentMethodResponse' cannot be null.");
        }

        [TestMethod]
        [DataRow("auth")]
        [DataRow("sale")]
        public async Task Given_NetworkProcessingMode_When_GetPaymentMethodDetails_Then_RetainedForAllFourNetworks(string mode)
        {
            // Arrange
            string wire = Mock("network-processing-modes.json", ("mode", mode));
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, wire);
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();

            // Act
            var response = await service.GetPaymentMethodDetailsAsync(MerchantId, PaymentMethodId);

            // Assert
            Assert.IsTrue(response.TryDeserializeOkResponse(out var paymentMethod));
            CollectionAssert.AreEqual(
                new[] { mode, mode, mode, mode },
                new string[]
                {
                    paymentMethod.Accel.NetworkProcessingMode, paymentMethod.Nyce.NetworkProcessingMode,
                    paymentMethod.Pulse.NetworkProcessingMode, paymentMethod.Star.NetworkProcessingMode
                });
            ManagementAssert.Json(wire, mock.Serialize(paymentMethod));
        }

        [TestMethod]
        [DataRow("PIN")]
        [DataRow("NO PIN")]
        public async Task Given_Valuelink_When_RequestPaymentMethod_Then_UsesReplacementFieldsAndDropsLegacyFields(string pin)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, Mock("valuelink-response-with-legacy-fields.json", ("pin", pin)));
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();
            var setup = new PaymentMethodSetupInfo
            {
                Type = PaymentMethodSetupInfo.TypeEnum.Valuelink,
                Valuelink = new ValuelinkInfo
                {
                    AlternateMerchantNumber = "alternate-1",
                    AuthorisationMid = "value-mid",
                    PinSupport = pin == "PIN" ? ValuelinkInfo.PinSupportEnum.PIN : ValuelinkInfo.PinSupportEnum.NOPIN
                }
            };

            // Act
            var response = await service.RequestPaymentMethodAsync(MerchantId, setup);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, SettingsPath, Mock("request-valuelink.json", ("pin", pin)));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var created));
            ManagementAssert.Json(Mock("valuelink-response.json", ("pin", pin)), mock.Serialize(created));
        }

        #endregion

        #region Klarna regions

        [TestMethod]
        [DataRow("NA")]
        [DataRow("EU")]
        [DataRow("CH")]
        [DataRow("AU")]
        [DataRow("US")]
        [DataRow("CA")]
        public async Task Given_KlarnaRegion_When_RequestPaymentMethod_Then_SendsAndReturnsRegion(string region)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, Mock("klarna-response.json", ("region", region)));
            var service = mock.Service<IPaymentMethodsMerchantLevelService>();
            var setup = new PaymentMethodSetupInfo
            {
                Type = PaymentMethodSetupInfo.TypeEnum.Klarna,
                Klarna = new KlarnaInfo
                {
                    DisputeEmail = "disputes@example.test",
                    Region = KlarnaInfo.RegionEnum.FromStringOrDefault(region),
                    SupportEmail = "support@example.test"
                }
            };

            // Act
            var response = await service.RequestPaymentMethodAsync(MerchantId, setup);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, SettingsPath, Mock("request-klarna.json", ("region", region)));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var created));
            Assert.AreEqual(KlarnaResponseInfo.RegionEnum.FromStringOrDefault(region), created.Klarna.Region);
            Assert.AreEqual(false, created.Klarna.AutoCapture);
        }

        #endregion
    }
}

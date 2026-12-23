using System.Text;
using System.Text.Json;
using Adyen.Checkout.Client;
using Adyen.Checkout.Extensions;
using Adyen.Checkout.Models;
using Adyen.Core.Converters;
using Adyen.Core.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Checkout
{
    [TestClass]
    public class NullableOptionSerializationTest
    {
        private readonly JsonSerializerOptionsProvider _jsonSerializerOptionsProvider;

        public NullableOptionSerializationTest()
        {
            using IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureCheckout((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                    });
                })
                .Build();

            _jsonSerializerOptionsProvider = testHost.Services.GetRequiredService<JsonSerializerOptionsProvider>();
        }

        // Passes: nullable reference-type Option<string?> with null value serializes correctly.
        [TestMethod]
        public void Given_PaymentLinkRequest_When_NullableString_IsExplicitlyNull_Then_Serializes_Without_Error()
        {
            var request = new PaymentLinkRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                CountryCode = null,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsNotNull(json);
            Assert.IsFalse(json.Contains("countryCode"), "Null optional string should be omitted from JSON output.");
        }

        [TestMethod]
        public void Given_PaymentLinkRequest_When_NullableBool_IsExplicitlyNull_Then_Serializes_Without_Error()
        {
            var request = new PaymentLinkRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                Reusable = null,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsNotNull(json);
            Assert.IsFalse(json.Contains("reusable"), "Null optional bool should be omitted from JSON output.");
        }

        [TestMethod]
        public void Given_PaymentLinkRequest_When_NullableInt_IsExplicitlyNull_Then_Serializes_Without_Error()
        {
            var request = new PaymentLinkRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                CaptureDelayHours = null,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsNotNull(json);
            Assert.IsFalse(json.Contains("captureDelayHours"), "Null optional int should be omitted from JSON output.");
        }

        [TestMethod]
        public void Given_CreateCheckoutSessionRequest_When_NullableDate_IsExplicitlyNull_Then_Serializes_Without_Error()
        {
            var request = new CreateCheckoutSessionRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                ReturnUrl = "https://example.com",
                DateOfBirth = null,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsNotNull(json);
            Assert.IsFalse(json.Contains("dateOfBirth"), "Null optional DateOnly? should be omitted from JSON output.");
        }

        [TestMethod]
        public void Given_CreateCheckoutSessionRequest_When_NullableDateTime_IsExplicitlyNull_Then_Serializes_Without_Error()
        {
            var request = new CreateCheckoutSessionRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                ReturnUrl = "https://example.com",
                ExpiresAt = null,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsNotNull(json);
            Assert.IsFalse(json.Contains("expiresAt"), "Null optional DateTimeOffset? should be omitted from JSON output.");
        }

        [TestMethod]
        public void Given_PaymentLinkRequest_When_NullableBool_HasValue_Then_Serializes_Correctly()
        {
            var request = new PaymentLinkRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                Reusable = true,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsTrue(json.Contains("\"reusable\":true"), "Non-null optional bool should appear in JSON output.");
        }

        [TestMethod]
        public void Given_PaymentLinkRequest_When_NullableInt_HasValue_Then_Serializes_Correctly()
        {
            var request = new PaymentLinkRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                CaptureDelayHours = 5,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsTrue(json.Contains("\"captureDelayHours\":5"), "Non-null optional int should appear in JSON output.");
        }

        [TestMethod]
        public void Given_CreateCheckoutSessionRequest_When_NullableDateTime_HasValue_Then_Serializes_Correctly()
        {
            var expiresAt = new DateTimeOffset(2026, 12, 31, 23, 59, 59, TimeSpan.Zero);
            var request = new CreateCheckoutSessionRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                ReturnUrl = "https://example.com",
                ExpiresAt = expiresAt,
            };

            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);

            Assert.IsTrue(json.Contains("expiresAt"), "Non-null optional DateTimeOffset? should appear in JSON output.");
        }

        [TestMethod]
        public void Given_PaymentLinkRequest_When_NullableBool_IsExplicitlyNull_Then_RoundTrip_Produces_No_Value()
        {
            var original = new PaymentLinkRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                Reusable = null,
            };

            string json = JsonSerializer.Serialize(original, _jsonSerializerOptionsProvider.Options);
            var deserialized = JsonSerializer.Deserialize<PaymentLinkRequest>(json, _jsonSerializerOptionsProvider.Options);

            Assert.IsNotNull(deserialized);
            Assert.IsNull(deserialized.Reusable, "Omitted null bool should deserialize back as null.");
        }

        [TestMethod]
        public void Given_PaymentLinkRequest_When_NullableBool_HasValue_Then_RoundTrip_Preserves_Value()
        {
            var original = new PaymentLinkRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                Reusable = true,
            };

            string json = JsonSerializer.Serialize(original, _jsonSerializerOptionsProvider.Options);
            var deserialized = JsonSerializer.Deserialize<PaymentLinkRequest>(json, _jsonSerializerOptionsProvider.Options);

            Assert.IsNotNull(deserialized);
            Assert.AreEqual(true, deserialized.Reusable);
        }

        [TestMethod]
        public void Given_ThreeDSecureData_ByteArray_Bare_And_DI_Produce_Same_Bytes()
        {
            // Both bare and DI mode use ByteArrayConverter (UTF-8), so results must be identical.
            string json = "{\"cavv\":\"dGVzdA==\"}";

            var bareResult = JsonSerializer.Deserialize<ThreeDSecureData>(json);
            var diResult = JsonSerializer.Deserialize<ThreeDSecureData>(json, _jsonSerializerOptionsProvider.Options);

            CollectionAssert.AreEqual(diResult.Cavv, bareResult.Cavv,
                "Bare and DI deserialization must produce identical byte[] values.");
        }

        [TestMethod]
        public void Given_ThreeDSecureData_ByteArray_Bare_Produces_UTF8_Bytes()
        {
            string json = "{\"cavv\":\"dGVzdA==\"}";
            byte[] expected = Encoding.UTF8.GetBytes("dGVzdA==");

            var result = JsonSerializer.Deserialize<ThreeDSecureData>(json);

            CollectionAssert.AreEqual(expected, result.Cavv,
                "Bare deserialization must use UTF-8 encoding (ByteArrayConverter semantics), not Base64.");
        }

        [TestMethod]
        public void Given_EnhancedSchemeData_When_Serialized_And_Deserialized_Then_Wire_Names_Match()
        {
            // Arrange
            var request = new CreateCheckoutSessionRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                ReturnUrl = "https://example.com",
                EnhancedSchemeData = new EnhancedSchemeData
                {
                    LevelTwoThree = new LevelTwoThree
                    {
                        CustomerReferenceNumber = "customer-123",
                        TotalTaxAmount = 500L,
                    }
                },
            };

            // Act + Assert - request serializes with the expected nested wire names
            string json = JsonSerializer.Serialize(request, _jsonSerializerOptionsProvider.Options);
            StringAssert.Contains(json, "\"enhancedSchemeData\"");
            StringAssert.Contains(json, "\"levelTwoThree\"");
            StringAssert.Contains(json, "\"customerReferenceNumber\":\"customer-123\"");
            StringAssert.Contains(json, "\"totalTaxAmount\":500");

            // Act + Assert - response deserializes the same nested structure
            const string responseJson = "{\"id\":\"CS0068299CB8DA273A\",\"enhancedSchemeData\":{\"levelTwoThree\":{\"customerReferenceNumber\":\"customer-123\",\"totalTaxAmount\":500}}}";
            var response = JsonSerializer.Deserialize<CreateCheckoutSessionResponse>(responseJson, _jsonSerializerOptionsProvider.Options);
            Assert.IsNotNull(response?.EnhancedSchemeData?.LevelTwoThree);
            Assert.AreEqual("customer-123", response.EnhancedSchemeData.LevelTwoThree.CustomerReferenceNumber);
            Assert.AreEqual(500L, response.EnhancedSchemeData.LevelTwoThree.TotalTaxAmount);

            // Assert - unset enhancedSchemeData is omitted from the JSON output
            var unsetRequest = new CreateCheckoutSessionRequest
            {
                Amount = new Amount { Currency = "EUR", Value = 1000 },
                MerchantAccount = "TestMerchant",
                Reference = "test-ref",
                ReturnUrl = "https://example.com",
            };
            string unsetJson = JsonSerializer.Serialize(unsetRequest, _jsonSerializerOptionsProvider.Options);
            Assert.IsFalse(unsetJson.Contains("enhancedSchemeData"), "Unset enhancedSchemeData should be omitted from JSON output.");
        }

        [TestMethod]
        public void Given_TokenMandate_When_PreviousMandateId_And_PurposeCode_Set_Then_RoundTrip_Preserves_Values()
        {
            // Arrange
            var original = new TokenMandate
            {
                PreviousMandateId = "MANDATE-123",
                PurposeCode = "PAYMENT",
            };

            // Act
            string json = JsonSerializer.Serialize(original, _jsonSerializerOptionsProvider.Options);
            var deserialized = JsonSerializer.Deserialize<TokenMandate>(json, _jsonSerializerOptionsProvider.Options);

            // Assert
            StringAssert.Contains(json, "\"previousMandateId\":\"MANDATE-123\"");
            StringAssert.Contains(json, "\"purposeCode\":\"PAYMENT\"");
            Assert.IsNotNull(deserialized);
            Assert.AreEqual("MANDATE-123", deserialized.PreviousMandateId);
            Assert.AreEqual("PAYMENT", deserialized.PurposeCode);
        }
    }
}

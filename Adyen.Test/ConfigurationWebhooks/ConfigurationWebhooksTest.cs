using Adyen.ConfigurationWebhooks.Extensions;
using Adyen.ConfigurationWebhooks.Handlers;
using Adyen.ConfigurationWebhooks.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AccountHolder = Adyen.ConfigurationWebhooks.Models.AccountHolder;
using BalanceAccount = Adyen.ConfigurationWebhooks.Models.BalanceAccount;
using Phone = Adyen.ConfigurationWebhooks.Models.Phone;

namespace Adyen.Test.ConfigurationWebhooks
{
    [TestClass]
    public class ConfigurationWebhooksTest
    {
        private IConfigurationWebhooksHandler _configurationWebhooksHandler;

        private IHost _host;

        [TestInitialize]
        public void Initialize()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureConfigurationWebhooks((context, services, config) =>
                {
                    services.AddConfigurationWebhooksHandler();
                })
                .Build();

            _configurationWebhooksHandler = _host.Services.GetRequiredService<IConfigurationWebhooksHandler>();
        }

        [TestCleanup]
        public void DisposeHost() => _host?.Dispose();

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_NetworkToken_Created()
        {
            // Arrange
            string json =
                TestUtilities.GetTestFileContent("mocks/configurationwebhooks/network-token-notification.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializeNetworkTokenNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(NetworkTokenNotificationRequest.TypeEnum.BalancePlatformNetworkTokenCreated, r.Type);
            Assert.AreEqual(DateTimeOffset.Parse("2025-05-20T07:44:26.101Z"), r.Timestamp);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_AccountHolder_Created()
        {
            // Arrange
            string json =
                TestUtilities.GetTestFileContent("mocks/configurationwebhooks/account-holder-notification.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializeAccountHolderNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(AccountHolderNotificationRequest.TypeEnum.BalancePlatformAccountHolderCreated, r.Type);
            Assert.AreEqual(DateTimeOffset.Parse("2024-12-15T15:42:03+01:00"), r.Timestamp);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);

            Assert.IsNotNull(r.Data.AccountHolder);
            Assert.AreEqual("Shelly Eller", r.Data.AccountHolder.Description);
            Assert.AreEqual("LE00000000000000000001", r.Data.AccountHolder.LegalEntityId);
            Assert.AreEqual("YOUR_REFERENCE-2412C", r.Data.AccountHolder.Reference);
            Assert.AreEqual("AH00000000000000000001", r.Data.AccountHolder.Id);
            Assert.AreEqual(AccountHolder.StatusEnum.Active, r.Data.AccountHolder.Status);

            Assert.IsNotNull(r.Data.AccountHolder.ContactDetails);
            Assert.AreEqual("test@adyen.com", r.Data.AccountHolder.ContactDetails.Email);

            Assert.IsNotNull(r.Data.AccountHolder.ContactDetails.Phone);
            Assert.AreEqual("0612345678", r.Data.AccountHolder.ContactDetails.Phone.Number);
            Assert.AreEqual(Phone.TypeEnum.Mobile, r.Data.AccountHolder.ContactDetails.Phone.Type);

            Assert.IsNotNull(r.Data.AccountHolder.ContactDetails.Address);
            Assert.AreEqual("23", r.Data.AccountHolder.ContactDetails.Address.HouseNumberOrName);
            Assert.AreEqual("Amsterdam", r.Data.AccountHolder.ContactDetails.Address.City);
            Assert.AreEqual("NL", r.Data.AccountHolder.ContactDetails.Address.Country);
            Assert.AreEqual("12345", r.Data.AccountHolder.ContactDetails.Address.PostalCode);
            Assert.AreEqual("Main Street 1", r.Data.AccountHolder.ContactDetails.Address.Street);

            Assert.IsNotNull(r.Data.AccountHolder.Capabilities);
            Assert.IsTrue(r.Data.AccountHolder.Capabilities["issueCard"].Enabled);
            Assert.IsFalse(r.Data.AccountHolder.Capabilities["issueCard"].Allowed);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_BalanceAccount_Updated()
        {
            // Arrange
            string json =
                TestUtilities.GetTestFileContent("mocks/configurationwebhooks/balance-account-notification.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializeBalanceAccountNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(BalanceAccountNotificationRequest.TypeEnum.BalancePlatformBalanceAccountUpdated, r.Type);
            Assert.AreEqual(DateTimeOffset.Parse("2024-12-15T15:42:03+01:00"), r.Timestamp);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);

            Assert.IsNotNull(r.Data.BalanceAccount);
            Assert.AreEqual("AH00000000000000000001", r.Data.BalanceAccount.AccountHolderId);
            Assert.AreEqual("EUR", r.Data.BalanceAccount.DefaultCurrencyCode);
            Assert.AreEqual("BA00000000000000000001", r.Data.BalanceAccount.Id);
            Assert.AreEqual(BalanceAccount.StatusEnum.Active, r.Data.BalanceAccount.Status);
            Assert.AreEqual("Europe/Amsterdam", r.Data.BalanceAccount.TimeZone);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_CardOlder_Created()
        {
            // Arrange
            string json = TestUtilities.GetTestFileContent("mocks/configurationwebhooks/card-order-notification.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializeCardOrderNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(CardOrderNotificationRequest.TypeEnum.BalancePlatformCardorderCreated, r.Type);
            // Assert.AreEqual(DateTimeOffset.Parse("2024-01-01T12:00:00Z"), r.Timestamp); // Timestamp is not in the new payload.

            Assert.IsNotNull(r.Data);

            Assert.IsNotNull(r.Data.Card);
            Assert.AreEqual(CardOrderItemDeliveryStatus.StatusEnum.Processing, r.Data.Card.Status);

            Assert.AreEqual("OI00000000000000000000001", r.Data.CardOrderItemId);
            Assert.AreEqual("PI00000000000000000000001", r.Data.PaymentInstrumentId);

            Assert.IsNotNull(r.Data.Pin);
            Assert.AreEqual(CardOrderItemDeliveryStatus.StatusEnum.Processing, r.Data.Pin.Status);

            Assert.AreEqual("dhlInternationalExpressBulk", r.Data.ShippingMethod);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_Score_Triggered()
        {
            // Arrange
            string json = TestUtilities.GetTestFileContent("mocks/configurationwebhooks/score-notification.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializeScoreNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(ScoreNotificationRequest.TypeEnum.BalancePlatformScoreTriggered, r.Type);
            Assert.AreEqual(DateTimeOffset.Parse("2023-03-16T13:58:31+01:00"), r.Timestamp);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);
            Assert.AreEqual(DateTimeOffset.Parse("2023-03-16T13:58:31+01:00"), r.Data.CreationDate);
            Assert.AreEqual("V4HZ4RBFJGXXGN82", r.Data.Id);

            Assert.IsNotNull(r.Data.AccountHolder);
            Assert.AreEqual("YOUR_ACCOUNT_HOLDER_REFERENCE", r.Data.AccountHolder.Reference);
            Assert.AreEqual("S.Hopper - Staff 123", r.Data.AccountHolder.Description);
            Assert.AreEqual("AH00000000000000000000001", r.Data.AccountHolder.Id);

            Assert.AreEqual(47, r.Data.RiskScore);

            Assert.IsNotNull(r.Data.ScoreSignalsTriggered);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_Mandate_Created()
        {
            // Arrange
            string json = TestUtilities.GetTestFileContent("mocks/configurationwebhooks/mandate-notification.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializeMandateNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(MandateNotificationRequest.TypeEnum.BalancePlatformMandateCreated, r.Type);
            Assert.AreEqual(DateTimeOffset.Parse("2025-09-16T07:33:51.833Z"), r.Timestamp);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("AdyenPspService", r.Data.BalancePlatform);

            Assert.IsNotNull(r.Data.Mandate);
            Assert.AreEqual("AdyenBank-GBP-00001", r.Data.Mandate.BalanceAccountId);
            Assert.AreEqual("MNDT6NB67H39C22252CRV22337R8", r.Data.Mandate.Id);
            Assert.AreEqual("PI323FR223MHK85MKTGKDDJCZ", r.Data.Mandate.PaymentInstrumentId);
            Assert.AreEqual(Mandate.StatusEnum.Approved, r.Data.Mandate.Status);
            Assert.AreEqual(Mandate.TypeEnum.Bacs, r.Data.Mandate.Type);

            Assert.IsNotNull(r.Data.Mandate.Counterparty);
            Assert.IsNotNull(r.Data.Mandate.Counterparty.AccountHolder);
            Assert.AreEqual("Creditor Name", r.Data.Mandate.Counterparty.AccountHolder.FullName);

            Assert.AreEqual(DateTimeOffset.Parse("2025-09-16T07:33:50.076Z"), r.Data.Mandate.CreatedAt);
            Assert.AreEqual(DateTimeOffset.Parse("2025-09-16T07:33:50.076Z"), r.Data.Mandate.UpdatedAt);

            Assert.IsNotNull(r.Data.Mandate.Counterparty.AccountIdentification);
            Assert.AreEqual("10809699", r.Data.Mandate.Counterparty.AccountIdentification.AccountNumber);
            Assert.AreEqual("405081", r.Data.Mandate.Counterparty.AccountIdentification.SortCode);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_PaymentInstrument_Created()
        {
            // Arrange
            string json =
                TestUtilities.GetTestFileContent(
                    "mocks/configurationwebhooks/balancePlatform.paymentInstrument.created.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializePaymentNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(PaymentNotificationRequest.TypeEnum.BalancePlatformPaymentInstrumentCreated, r.Type);
            Assert.AreEqual(DateTimeOffset.Parse("2024-12-15T15:42:03+01:00"), r.Timestamp);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);

            Assert.IsNotNull(r.Data.PaymentInstrument);
            Assert.AreEqual("BA00000000000000000001", r.Data.PaymentInstrument.BalanceAccountId);
            Assert.AreEqual("C. Holden - card", r.Data.PaymentInstrument.Description);
            Assert.AreEqual("GB", r.Data.PaymentInstrument.IssuingCountryCode);
            Assert.AreEqual(PaymentInstrument.StatusEnum.Active, r.Data.PaymentInstrument.Status);
            Assert.AreEqual(PaymentInstrument.TypeEnum.Card, r.Data.PaymentInstrument.Type);
            Assert.AreEqual("PI00000000000000000001", r.Data.PaymentInstrument.Id);

            Assert.IsNotNull(r.Data.PaymentInstrument.Card);
            Assert.AreEqual("Carl Holden", r.Data.PaymentInstrument.Card.CardholderName);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_PaymentInstrument_Created_With_AdditionalBankAccountIdentifications()
        {
            // Arrange
            string json =
                TestUtilities.GetTestFileContent(
                    "mocks/configurationwebhooks/balancePlatform.paymentInstrument.created-bank-account-with-additional-iban.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializePaymentNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreEqual(PaymentNotificationRequest.TypeEnum.BalancePlatformPaymentInstrumentCreated, r.Type);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);

            Assert.IsNotNull(r.Data.PaymentInstrument);
            Assert.AreEqual("BA00000000000000000001", r.Data.PaymentInstrument.BalanceAccountId);
            Assert.AreEqual("NL", r.Data.PaymentInstrument.IssuingCountryCode);
            Assert.AreEqual(PaymentInstrument.StatusEnum.Active, r.Data.PaymentInstrument.Status);
            Assert.AreEqual(PaymentInstrument.TypeEnum.BankAccount, r.Data.PaymentInstrument.Type);
            Assert.AreEqual("PI00000000000000000001", r.Data.PaymentInstrument.Id);

            Assert.IsNotNull(r.Data.PaymentInstrument.AdditionalBankAccountIdentifications);
            Assert.AreEqual(1, r.Data.PaymentInstrument.AdditionalBankAccountIdentifications.Count);

            var additionalId = r.Data.PaymentInstrument.AdditionalBankAccountIdentifications[0];
            Assert.IsNotNull(additionalId.IbanAccountIdentification);
            Assert.AreEqual(IbanAccountIdentification.TypeEnum.Iban, additionalId.IbanAccountIdentification.Type);
            Assert.AreEqual("GB29NWBK60161331926819", additionalId.IbanAccountIdentification.Iban);
            Assert.AreEqual("NWBKGB2L", additionalId.IbanAccountIdentification.Bic);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_SweepExecution_Failed()
        {
            // Arrange
            string json =
                TestUtilities.GetTestFileContent(
                    "mocks/configurationwebhooks/balancePlatform.balanceAccountSweepExecution.failed.json");

            // Act
            var r = _configurationWebhooksHandler.DeserializeSweepExecutionNotificationRequest(json);

            // Assert
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.AreSame(
                SweepExecutionNotificationRequest.TypeEnum.BalancePlatformBalanceAccountSweepExecutionFailed,
                r.Type);
            Assert.AreEqual(DateTimeOffset.Parse("2026-10-28T10:15:31+01:00"), r.Timestamp);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("SE00000000000000000001", r.Data.Id);
            Assert.AreEqual("BA00000000000000000001", r.Data.BalanceAccountId);
            Assert.AreEqual("SWP00000000000000000001", r.Data.BalanceAccountSweepId);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);
            Assert.AreSame(SweepExecutionNotificationData.ResultEnum.Failed, r.Data.Result);
            Assert.AreEqual(DateTimeOffset.Parse("2026-10-28T10:15:30+01:00"), r.Data.TriggeredAt);

            Assert.IsNotNull(r.Data.ResultDetails);
            Assert.AreEqual("Insufficient funds", r.Data.ResultDetails.Reason);
            Assert.AreEqual("INSUFFICIENT_FUNDS", r.Data.ResultDetails.ReasonCode);
            Assert.IsTrue(r.Data.ResultDetails.SweepConfigurationDisabled);
            Assert.AreEqual("TR00000000000000000001", r.Data.ResultDetails.TransferId);
        }

        [TestMethod]
        public void Given_Deserialize_When_Event_Is_SweepExecution_With_Unknown_Enums()
        {
            // Arrange
            const string unknownType = "balancePlatform.balanceAccountSweepExecution.unknown";
            const string unknownResult = "unknown-future-result";
            string json =
                $"{{\"data\":{{\"balancePlatform\":\"YOUR_BALANCE_PLATFORM\",\"result\":\"{unknownResult}\"}},\"environment\":\"test\",\"type\":\"{unknownType}\"}}";

            // Act
            var r = _configurationWebhooksHandler.DeserializeSweepExecutionNotificationRequest(json);

            // Assert - known enum mappings resolve to singletons, unknown values return null in FromStringOrDefault
            Assert.AreSame(
                SweepExecutionNotificationRequest.TypeEnum.BalancePlatformBalanceAccountSweepExecutionSucceeded,
                SweepExecutionNotificationRequest.TypeEnum.FromStringOrDefault("balancePlatform.balanceAccountSweepExecution.succeeded"));
            Assert.AreSame(
                SweepExecutionNotificationRequest.TypeEnum.BalancePlatformBalanceAccountSweepExecutionSkipped,
                SweepExecutionNotificationRequest.TypeEnum.FromStringOrDefault("balancePlatform.balanceAccountSweepExecution.skipped"));
            Assert.AreSame(
                SweepExecutionNotificationRequest.TypeEnum.BalancePlatformBalanceAccountSweepExecutionFailed,
                SweepExecutionNotificationRequest.TypeEnum.FromStringOrDefault("balancePlatform.balanceAccountSweepExecution.failed"));
            Assert.IsNull(SweepExecutionNotificationRequest.TypeEnum.FromStringOrDefault(unknownType));

            Assert.AreSame(
                SweepExecutionNotificationData.ResultEnum.Succeeded,
                SweepExecutionNotificationData.ResultEnum.FromStringOrDefault("succeeded"));
            Assert.AreSame(
                SweepExecutionNotificationData.ResultEnum.Skipped,
                SweepExecutionNotificationData.ResultEnum.FromStringOrDefault("skipped"));
            Assert.AreSame(
                SweepExecutionNotificationData.ResultEnum.Failed,
                SweepExecutionNotificationData.ResultEnum.FromStringOrDefault("failed"));
            Assert.IsNull(SweepExecutionNotificationData.ResultEnum.FromStringOrDefault(unknownResult));

            // Assert - converter preserves unknown raw values per IEX-3037 IEnum pattern
            Assert.IsNotNull(r);
            Assert.AreEqual("test", r.Environment);
            Assert.IsNotNull(r.Type);
            Assert.AreEqual(unknownType, r.Type.Value);

            Assert.IsNotNull(r.Data);
            Assert.AreEqual("YOUR_BALANCE_PLATFORM", r.Data.BalancePlatform);
            Assert.IsNotNull(r.Data.Result);
            Assert.AreEqual(unknownResult, r.Data.Result.Value);
        }
    }
}
![NET api](https://user-images.githubusercontent.com/16090523/211498272-75a50b61-b1cc-482e-9278-c10a267efe27.png)
# Adyen .NET API Library
[![nuget](https://img.shields.io/nuget/v/adyen.svg)](https://www.nuget.org/packages/adyen/) [![nuget](https://img.shields.io/nuget/dt/adyen.svg)](https://www.nuget.org/packages/adyen/) ![.NET Build and Test](https://github.com/Adyen/adyen-dotnet-api-library/actions/workflows/build-and-test.yml/badge.svg)

This is the officially supported .NET library for the Adyen's APIs. Are you looking for examples? You can find our [.NET Integration examples on GitHub here](https://github.com/adyen-examples/adyen-dotnet-online-payments/).

## Supported API versions
The library supports all APIs under the following services:

| API                                                                                                        | Description                                                                                                                                                                                                                                                                                                                             | Service Name                                                   | Supported version |
|------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------|-------------------|
| [Adyen BinLookup API](https://docs.adyen.com/api-explorer/BinLookup/54/overview)                           | Endpoints for retrieving information, such as cost estimates, and 3D Secure supported version based on a given BIN. Current supported version                                                                                                                                                                                           | [BinLookup](Adyen/BinLookup)                                   | **v54**           |
| [Balance Control API](https://docs.adyen.com/api-explorer/BalanceControl/1/overview)                       | The Balance Control API lets you transfer funds between merchant accounts that belong to the same legal entity and are under the same company account.                                                                                                                                                                                  | [BalanceControl](Adyen/BalanceControl)                         | **v1**            |
| [Capital API](https://docs.adyen.com/api-explorer/capital/1/overview)                                      | Provides endpoints for embedding Adyen Capital into your marketplace or platform.                                                                                                                                                                                                                                                       | [Capital](Adyen/Capital)                                       | **v1**            |
| [Checkout API](https://docs.adyen.com/api-explorer/Checkout/71/overview)                                   | Adyen Checkout API provides a simple and flexible way to initiate and authorise online payments. You can use the same integration for payments made with cards (including 3D Secure), mobile wallets, and local payment methods (for example, iDEAL and Sofort).                                                                        | [Checkout](Adyen/Checkout)                                     | **v71**           |
| [Configuration API](https://docs.adyen.com/api-explorer/balanceplatform/2/overview)                        | The Configuration API enables you to create a platform where you can onboard your users as account holders and create balance accounts, cards, and business accounts.                                                                                                                                                                   | [BalancePlatform](Adyen/BalancePlatform)                       | **v2**            |
| [Data Protection API](https://docs.adyen.com/development-resources/data-protection-api)                    | Our Data Protection API allows you to process Subject Erasure Requests as mandated in General Data Protection Regulation (GDPR).                                                                                                                                                                                                        | [DataProtection](Adyen/DataProtection)                         | **v1**            |
| [Disputes API](https://docs.adyen.com/api-explorer/Disputes/30/overview)                                   | You can use the [Disputes API](https://docs.adyen.com/risk-management/disputes-api) to automate the dispute handling process so that you can respond to disputes and chargebacks as soon as they are initiated. The Disputes API lets you retrieve defense reasons, supply and delete defense documents, and accept or defend disputes. | [Disputes](Adyen/Disputes)                                     | **v30**           |
| [Legal Entity Management API](https://docs.adyen.com/api-explorer/legalentity/4/overview)                  | The Legal Entity Management API enables you to manage legal entities that contain information required for verification                                                                                                                                                                                                                 | [LegalEntityManagement](Adyen/LegalEntityManagement)           | **v4**            |
| [Management API](https://docs.adyen.com/api-explorer/Management/3/overview)                                | Configure and manage your Adyen company and merchant accounts, stores, and payment terminals.                                                                                                                                                                                                                                           | [Management](Adyen/Management)                                 | **v3**            |
| [Payments API](https://docs.adyen.com/api-explorer/Payment/68/overview)                                    | A set of API endpoints that allow you to initiate, settle, and modify payments on the Adyen payments platform. You can use the API to accept card payments (including One-Click and 3D Secure), bank transfers, ewallets, and many other payment methods.                                                                               | [Payments](Adyen/Payment)                                       | **v68**           |
| [Payments App API](https://docs.adyen.com/api-explorer/payments-app/1/overview)                            | The Payments App API is used to Board and manage the Adyen Payments App on your Android mobile devices.                                                                                                                                                                                                                                 | [PaymentsAppApi](Adyen/PaymentsApp)                            | **v1**            |
| [~~POS Mobile API~~](https://docs.adyen.com/api-explorer/possdk/68/overview)                               | ~~The POS Mobile API is used in the mutual authentication flow between an Adyen Android or iOS [POS Mobile SDK](https://docs.adyen.com/point-of-sale/ipp-mobile/) and the Adyen payments platform.~~ Use instead [SoftPOS configuration API](https://docs.adyen.com/api-explorer/softpos-configuration-api/latest/overview).            | [POS Mobile](Adyen/PosMobile)                                  | **v68**           |
| [~~Payouts API~~](https://docs.adyen.com/api-explorer/Payout/68/overview)                                  | ~~A set of API endpoints that allow you to store payout details, confirm, or decline a payout.~~ Check [Payouts and Payments](https://docs.adyen.com/payouts/payout-service) guide.                                                                                                                                                     | [Payout](Adyen/Payout)                                         | **v68**           |
| [Recurring API](https://docs.adyen.com/api-explorer/Recurring/68/overview)                                 | The Recurring APIs allow you to manage and remove your tokens or saved payment details. Tokens should be created with validation during a payment request.                                                                                                                                                                              | [Recurring](Adyen/Recurring)                                   | **v68**           |
| [Session Authentication API](https://docs.adyen.com/api-explorer/sessionauthentication/1/overview)         | Create and manage the JSON Web Tokens (JWT) required for integrating [Onboarding](https://docs.adyen.com/platforms/onboard-users/components) and [Platform Experience](https://docs.adyen.com/platforms/build-user-dashboards) components.                                                                                              | [SessionAuthentication](Adyen/SessionAuthentication)           | **v1**            |
| [SoftPOS configuration API](https://docs.adyen.com/api-explorer/softpos-configuration-api/3/overview)     | Issue certificates for mutual authentication between the Adyen Mobile SDK and the Adyen payments platform.                                                                                                                                                                                                                               | [SoftPOSConfiguration](Adyen/SoftPOSConfiguration)             | **v3**            |
| [Stored Value API](https://docs.adyen.com/payment-methods/gift-cards/stored-value-api)                     | Manage both online and point-of-sale gift cards and other stored-value cards.                                                                                                                                                                                                                                                           | [StoredValue](Adyen/StoredValue)                               | **v46**           |
| [Terminal API (Cloud communications)](https://docs.adyen.com/point-of-sale/choose-your-architecture/cloud) | Our point-of-sale integration.                                                                                                                                                                                                                                                                                                          | [Cloud-based Terminal API](Adyen/TerminalApi/Services)         | **v1**            |      |
| [Terminal API (Local communications)](https://docs.adyen.com/point-of-sale/choose-your-architecture/local) | Our point-of-sale integration.                                                                                                                                                                                                                                                                                                          | [Local-based Terminal API](Adyen/TerminalApi/Services) | **v1**            |      |
| [Transfers API](https://docs.adyen.com/api-explorer/transfers/4/overview)                                  | The Transfers API provides endpoints that you can use to get information about all your transactions, move funds within your balance platform or send funds from your balance platform to a transfer instrument.                                                                                                                        | [Transfers](Adyen/Transfers)                                   | **v4**            |

## Supported Webhook versions
The library supports all webhooks under the following model directories:

| Webhooks                                                                                          | Description                                                                                                                                                                                                                      | Model Name                                                                    | Supported Version |
|---------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------|-------------------|
| [Authentication Webhooks](https://docs.adyen.com/api-explorer/Checkout/latest/overview)           | You can use the same integration for payments made with cards (including 3D Secure), mobile wallets, and local payment methods (for example, iDEAL and Sofort).                                                                  | [AcsWebhooks](Adyen/AcsWebhooks/Models)                                       | **v1**            |
| [Balance Webhooks](https://docs.adyen.com/api-explorer/balance-webhooks/1/overview)               | Adyen sends webhooks to inform you of balance changes in your balance platform.                                                                                                                   | [BalanceWebhooks](Adyen/BalanceWebhooks/Models)                               | **v1**            |
| [Configuration Webhooks](https://docs.adyen.com/api-explorer/balanceplatform-webhooks/2/overview) | You can use these webhooks to build your implementation. For example, you can use this information to update internal statuses when the status of a capability is changed.                                                       | [ConfigurationWebhooks](Adyen/ConfigurationWebhooks/Models)                   | **v2**            |
| [Management Webhooks](https://docs.adyen.com/api-explorer/ManagementNotification/3/overview)      | Adyen uses webhooks to inform your system about events that happen with your Adyen company and merchant accounts, stores, payment terminals, and payment methods when using Management API.                                      | [ManagementWebhooks](Adyen/ManagementWebhooks/Models)                         | **v3**            |
| [Negative Balance Warning Webhooks](https://docs.adyen.com/api-explorer/Webhooks/1/overview)      | Adyen sends this webhook to inform you about a balance account whose balance has been negative for a given number of days.                                                                                                       | [NegativeBalanceWarningWebhooks](Adyen/NegativeBalanceWarningWebhooks/Models) | **v1**            |
| [Notification Webhooks](https://docs.adyen.com/api-explorer/Webhooks/1/overview)                  | We use webhooks to send you updates about payment status updates, newly available reports, and other events that you can subscribe to. For more information, refer to our documentation                                          | [Notification](Adyen/Webhooks/Models)                                         | **v1**            |
| [Relayed Authorization Webhooks](https://docs.adyen.com/api-explorer/relayed-authorisation-webhooks/4/overview)  | Adyen sends webhooks to inform your system about events related to transaction authorizations.                                                                                                    | [RelayedAuthorizationWebhooks](Adyen/RelayedAuthorizationWebhooks/Models)     | **v4**            |
| [Report Webhooks](https://docs.adyen.com/api-explorer/report-webhooks/1/overview)                 | You can download reports programmatically by making an HTTP GET request, or manually from your Balance Platform Customer Area                                                                                                    | [ReportWebhooks](Adyen/ReportWebhooks/Models)                                 | **v1**            |
| [Tokenization Webhooks](https://docs.adyen.com/api-explorer/Tokenization-webhooks/1/overview)     | Adyen sends webhooks to inform you about the creation and changes to the recurring tokens.                                                                                                        | [TokenizationWebhooks](Adyen/TokenizationWebhooks/Models)                     | **v1**            |
| [Transaction Webhooks](https://docs.adyen.com/api-explorer/transaction-webhooks/4/overview)       | Adyen sends webhooks to inform your system about incoming and outgoing transfers in your platform. You can use these webhooks to build your implementation. For example, you can use this information to update balances in your own dashboards or to keep track of incoming funds. | [TransactionWebhooks](Adyen/TransactionWebhooks/Models)                       | **v4**            |
| [Transfer Webhooks](https://docs.adyen.com/api-explorer/transfer-webhooks/4/overview)             | You can use these webhooks to build your implementation. For example, you can use this information to update balances in your own dashboards or to keep track of incoming funds.                                                 | [TransferWebhooks](Adyen/TransferWebhooks/Models)                             | **v4**            |

For more information, refer to our [documentation](https://docs.adyen.com/) or the [API Explorer](https://docs.adyen.com/api-explorer/).

## Prerequisites
- [Adyen Test Account](https://docs.adyen.com/get-started-with-adyen)
- [Adyen API key](https://docs.adyen.com/development-resources/api-credentials#generate-api-key). For testing, your API credential needs to have the [API PCI Payments role](https://docs.adyen.com/development-resources/api-credentials#roles).
- Adyen .NET API Library targets .NET 8, .NET Framework 4.6.2, and .NET Standard 2.0.

> We recommend .NET 10 LTS for new applications. Microsoft support for .NET 8 ends on
> [November 10, 2026](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).
> The library retains its `net8.0` target for compatibility, including use from .NET 10 applications.

## Installation
Simply download and restore nuget packages https://www.nuget.org/packages/Adyen/
or install it from package manager
```
PM> Install-Package Adyen -Version x.x.x
```
## Using the library

In a .NET 8 console application, install the library and the hosting package:

```sh
dotnet add package Adyen
dotnet add package Microsoft.Extensions.Hosting --version 8.0.1
```

Generated endpoint interfaces are deprecated and will be removed in the next major release.
Replace `IPaymentsService` with `PaymentsService` in constructors and `GetRequiredService` calls.
Keep `AddPaymentsService()`, your HTTP configuration, and endpoint calls unchanged.
If you mock the interface, you can [inject a test HTTP handler instead](Adyen.Test/Checkout/PaymentsServiceTest.cs).

The following example makes a Checkout payment request. Since v35, use object initializers for model properties:
```csharp
using Adyen.Checkout.Models;
using Adyen.Checkout.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Adyen.Core.Client;
using Adyen.Core.Options;
using Adyen.Checkout.Extensions;

using IHost host = Host.CreateDefaultBuilder()
          .ConfigureCheckout(
              (context, services, config) =>
              {
                  config.ConfigureAdyenOptions(options =>
                  {
                      options.AdyenApiKey = context.Configuration["ADYEN_API_KEY"];
                      options.Environment = AdyenEnvironment.Test;
                  });

                  services.AddPaymentsService();
              })
          .Build();

var paymentsService = host.Services.GetRequiredService<PaymentsService>();

var request = new PaymentRequest
{
    Amount = new Amount { Currency = "EUR", Value = 1999 },
    MerchantAccount = "MY_MERCHANT_ACCOUNT",
    Reference = "reference",
    ReturnUrl = "https://adyen.com/",
    PaymentMethod = new CheckoutPaymentMethod(new CardDetails
    {
        Type = CardDetails.TypeEnum.Scheme,
        EncryptedCardNumber = "test_4111111111111111",
        EncryptedExpiryMonth = "test_03",
        EncryptedExpiryYear = "test_2030",
        EncryptedSecurityCode = "test_737",
        HolderName = "John Smith"
    })
};

var response = await paymentsService.PaymentsAsync(request);
if (response.TryDeserializeOkResponse(out var result))
{
    Console.WriteLine(result.ResultCode);
}
```

To use the Checkout API in the Live environment, set `Environment` to `Live` and provide your live endpoint URL prefix:

```csharp
config.ConfigureAdyenOptions(options =>
{
    options.AdyenApiKey = context.Configuration["ADYEN_API_KEY"];
    options.Environment = AdyenEnvironment.Live;
    options.LiveEndpointUrlPrefix = "your-live-endpoint-url-prefix";
});
```

The prefix is the value assigned to your account, not a full URL. For example, the prefix `mycompany` uses the endpoint `https://mycompany-checkout-live.adyenpayments.com/checkout/`.

Use the `RequestOptions` object to pass additional headers like the IdempotencyKey or other custom request header:
```csharp
var response = await paymentsService.PaymentsAsync(request, new RequestOptions().AddIdempotencyKey(Guid.NewGuid().ToString()));
```

### Regional SoftPOS endpoints

Set the region in the SoftPOS `ConfigureAdyenOptions` callback for live requests:

```csharp
config.ConfigureAdyenOptions(options =>
{
    options.Environment = AdyenEnvironment.Live;
    options.AdyenApiKey = context.Configuration["ADYEN_API_KEY"];
    options.Region = Adyen.Core.Options.AdyenRegion.NEA;
});
```

Supported regions are EU (the default), AU, US, APSE, and NEA. Unsupported live regions throw `ArgumentOutOfRangeException`.
TEST uses one endpoint for every region. A custom `HttpClient.BaseAddress` still takes precedence.
Region settings do not alter non-regional API endpoints or the legacy Terminal API configuration.

### Working with amounts
Adyen APIs work with minor units (e.g., 1000 for 10.00 EUR). The library provides an `AmountUtil` class to help you convert decimal amounts to minor units and vice versa, according to [Adyen's specific currency rules](https://docs.adyen.com/development-resources/currency-codes). 

The utility uses **banker's rounding** (`MidpointRounding.ToEven`) and is robust against case-sensitivity or whitespace in currency codes.

```csharp
using Adyen.Core.Utilities;

// Convert decimal amount to minor units (long)
long? minorUnits = AmountUtil.AmountToMinorUnits(12.34m, "EUR"); // Returns 1234
long? jpyMinorUnits = AmountUtil.AmountToMinorUnits(1234m, "jpy"); // Returns 1234 (0 decimals, case-insensitive)
long? bhdMinorUnits = AmountUtil.AmountToMinorUnits(12.345m, "BHD"); // Returns 12345 (3 decimals)

// Example of banker's rounding (MidpointRounding.ToEven)
long? rounded = AmountUtil.AmountToMinorUnits(12.345m, "EUR"); // Returns 1234

// Convert minor units (long) to decimal amount
decimal? amount = AmountUtil.MinorUnitsToAmount(1234L, "EUR"); // Returns 12.34
```

### Working with `byte[]` fields

Some API fields (e.g. `cavv`, `xid`, `tokenAuthenticationVerificationValue` on `ThreeDSecureData`) are typed as `byte[]`. The library serializes these using a UTF-8 pass-through: bytes are written as a UTF-8 string in JSON and read back as UTF-8 bytes — **no base64 encoding/decoding is applied by the library**.

Because the Adyen API expects these values as base64 strings in JSON, you must assign the **UTF-8 bytes of the base64 string** (not the raw decoded binary):

```csharp
// Correct: store the UTF-8 bytes of the base64 string
request.MpiData = new ThreeDSecureData
{
    Cavv = Encoding.UTF8.GetBytes("3q2+78r+ur7erb7vyv66vv////8="),
};

// Incorrect: raw binary bytes would produce garbled JSON
request.MpiData = new ThreeDSecureData
{
    Cavv = Convert.FromBase64String("3q2+78r+ur7erb7vyv66vv////8="),
};
```

The same applies to all other `byte[]` fields in the library.

### Serializing and Deserializing JSON Strings
The library uses custom JSON converters for all model types, handling oneOf polymorphism, optional-field omission, enum mapping, and more. Each model carries a class-level `[JsonConverter]` attribute, so `System.Text.Json` (STJ) discovers and applies the correct converter automatically — no explicit options are required for most models.

#### Deserialization with DI-provided options (recommended)
Build the host and resolve the `JsonSerializerOptionsProvider` from the service container to get the fully configured options:
~~~~ csharp
using Adyen.Checkout.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using Adyen.Checkout.Models;

IHost host = Host.CreateDefaultBuilder()
          .ConfigureCheckout(
              (context, services, config) =>
              {
                  config.ConfigureAdyenOptions(options =>
                  {
                      options.AdyenApiKey = context.Configuration["ADYEN_API_KEY"];
                      options.Environment = AdyenEnvironment.Test;
                  });
              })
          .Build();

var jsonSerializerOptionsProvider = host.Services.GetRequiredService<JsonSerializerOptionsProvider>();

// Deserialize using the library's options
var paymentRequest = JsonSerializer.Deserialize<PaymentRequest>("YOUR_JSON_STRING", jsonSerializerOptionsProvider.Options);

// Serialize using the library's options
var paymentResponse = new PaymentResponse(); // Replace with your actual PaymentResponse object
var json = JsonSerializer.Serialize(paymentResponse, jsonSerializerOptionsProvider.Options);
~~~~

#### Bare deserialization (no DI required)
You can choose to deserialize models directly without providing `JsonSerializerOptions`. Each model carries a class-level `[JsonConverter]` attribute that STJ discovers automatically:
~~~~ csharp
using System.Text.Json;
using Adyen.Checkout.Models;

// Deserialize without options
var amount = JsonSerializer.Deserialize<Amount>("{\"currency\":\"EUR\",\"value\":1000}");

// Serialize without options
var json = JsonSerializer.Serialize(amount);
~~~~
### Logging response bodies
Use `{{classname}}ServiceEvents` to observe API responses. Log response bodies **only on TEST** to prevent logging confidential data.

For `Payments`, `AddPaymentsService()` registers `PaymentsServiceEvents` automatically. After building the host, subscribe before calling `PaymentsAsync`. This example logs response metadata, not the body:
~~~~ csharp
using Microsoft.Extensions.Logging;

var events = host.Services.GetRequiredService<PaymentsServiceEvents>();
var logger = host.Services.GetRequiredService<ILogger<PaymentsService>>();
events.OnPayments += (sender, eventArgs) =>
{
    var apiResponse = eventArgs.ApiResponse;
    logger.LogInformation("{TotalSeconds,-9} | {Path} | {StatusCode} |", (apiResponse.DownloadedAt - apiResponse.RequestedAt).TotalSeconds, apiResponse.Path, apiResponse.StatusCode);
};
~~~~
### Running the tests
From the repository root, build the solution and run unit tests on .NET 10:
```sh
dotnet build
dotnet test Adyen.Test/Adyen.Test.csproj --framework net10.0
```

The test projects require the .NET 10 SDK. To run unit tests on .NET 8, use
`--framework net8.0` with the .NET 8 runtime installed.
Unit-test CI runs each framework independently on Ubuntu and Windows.
Integration tests call external APIs and run sequentially in a separate workflow.
See the [developer guide](DEVELOPERS_GUIDE.md) for local setup and the
[integration-test README](Adyen.IntegrationTest/README.md) for configuration.

> [!IMPORTANT] We have split and renamed `TerminalCloudApi.cs` to:
> 1. `TerminalApiAsyncService.cs` (which sends requests to `terminal-api.adyen.com/async`) and
> 2. `TerminalApiSyncService.cs` (which sends requests to `terminal-api.adyen.com/sync`)
> 3. `TerminalApiLocalService.cs` (which sends requests to your custom endpoint, f.e. `https://198.51.100.1:8443/nexo`)


### Using the Cloud Terminal API 
In order to submit POS request with Cloud Terminal API, you need to initialize the client with the **endpoints that it is closer to your region** when going **live**. The Endpoints are available as contacts in [ClientConfig](/Adyen/Constants/ClientConfig.cs).
For more information, visit our [documentation](https://docs.adyen.com/point-of-sale/design-your-integration/terminal-api/#live-endpoints)
```csharp
// Example for EU based region
using Adyen;
using Adyen.Constants;

var config = new Config
{
    XApiKey = "ADYEN_API_KEY",
    CloudApiEndPoint = ClientConfig.CloudApiEndPointEULive
};
var client = new Client(config);
```

Terminal API async responses and Terminal notifications can arrive at the same endpoint. In this case, choose the deserializer based on the message shape:

- `SaleToPOIResponse` → `Deserialize()`
- `SaleToPOIRequest` containing `DisplayRequest` or `EventNotification` → `DeserializeNotification()`

For example:

```csharp
using Newtonsoft.Json.Linq;

var serializer = new SaleToPoiMessageSerializer();
var message = JObject.Parse(payload);

if (message["SaleToPOIRequest"]?["DisplayRequest"] != null
    || message["SaleToPOIRequest"]?["EventNotification"] != null)
{
    SaleToPOIRequest notification = serializer.DeserializeNotification(payload);
}
else if (message["SaleToPOIResponse"] != null)
{
    SaleToPOIResponse response = serializer.Deserialize(payload);
}
```

### Example Cloud Terminal API integration `/sync`-endpoint
```c#
using System;
using Adyen.Model;
using Adyen.Model.TerminalApi;
using Adyen.Model.TerminalApi.Message;
using Adyen.Service;
using Environment = Adyen.Model.Environment;
 
namespace Adyen.Terminal
{
   public static class Program
   {
        private static void Main(string[] args)
        {
            var config = new Config() {
                XApiKey = "ADYEN_API_KEY",
                Environment = Environment.Test
            };
            var client = new Client(config, Environment.Test);
        }
       
        // Terminal-api `/sync` - `https://terminal-api-test.adyen.com/sync`
        private static SyncEndpointExample(Client client) {
            ITerminalApiSyncService terminalApiSyncService = new TerminalApiSyncService(client, new SaleToPoiMessageSerializer(), new SaleToPoiMessageSecuredEncryptor(), new SaleToPoiMessageSecuredSerializer());
            SaleToPOIResponse response = terminalApiSyncService.Request(GetPaymentRequest()); // Use: await terminalApiSyncService.RequestAsync(GetPaymentRequest()) for asynchronous communications.
            PaymentResponse paymentResponse = response.MessagePayload as PaymentResponse;
            Console.WriteLine(paymentResponse?.Response?.Result);
        }
       
        // Terminal-api `/async` - `https://terminal-api-test.adyen.com/async`
        private static AsyncEndpointExample(Client client) {
            ITerminalApiAsyncService terminalApiAsyncService = new TerminalApiAsyncService(client, new SaleToPoiMessageSerializer(), new SaleToPoiMessageSecuredEncryptor(), new SaleToPoiMessageSecuredSerializer());
            String response = terminalApiAsyncService.Request(GetPaymentRequest()); // Use: await terminalApiAsyncService.RequestAsync(GetPaymentRequest()) for asynchronous communications.
            Console.WriteLine(response);
        }
       
        private static SaleToPOIRequest GetPaymentRequest()
        {
            var serviceID = "SERVICE_ID"; // ServiceId should be unique for every request
            var saleID = "SALE_ID";
            var POIID = "SERIAL_NUMBER";
            var transactionID = "123459";
            SaleToPOIRequest saleToPOIRequest = new SaleToPOIRequest()
            {
                MessageHeader = new MessageHeader()
                {
                    MessageClass = MessageClassType.Service,
                    MessageCategory = MessageCategoryType.Payment,
                    MessageType = MessageType.Request,
                    ServiceID = serviceID,
                    SaleID = saleID,
                    POIID = POIID
                },
                MessagePayload = new PaymentRequest()
                {
                    SaleData = new SaleData()
                    {
                        SaleTransactionID = new TransactionIdentification()
                        {
                            TransactionID = transactionID,
                            TimeStamp = DateTime.Now
                        }
                    },
                    PaymentTransaction = new PaymentTransaction()
                    {
                        AmountsReq = new AmountsReq()
                        {
                            Currency = "EUR",
                            RequestedAmount = new decimal(13.37)
                        },
                    },
                }
            };
            return saleToPOIRequest;
        }
    }
}
```

### Using the Local Terminal API
The request and response payloads are identical to the Cloud Terminal API, however an additional encryption details object is required to send the requests. You can retrieve these details from the Customer Area, make sure you update your terminal to the latest version if you've updated these keys.
```csharp
using Adyen;
using Adyen.Security;

var encryptionCredentialDetails = new EncryptionCredentialDetails
{
    KeyVersion = 1,
    AdyenCryptoVersion = 1,
    KeyIdentifier = "CryptoKeyIdentifier12345",
    Password = "p@ssw0rd123456"
};
var config = new Config
{
    Environment = Model.Environment.Test,
    LocalTerminalApiEndpoint = @"https://_terminal_:8443/nexo/" // _terminal_ example: `https://198.51.100.1:8443/nexo` (can be found in the WIFI settings of your terminal)
};
var client = new Client(config);
ITerminalApiLocalService terminalApiLocalService = new TerminalApiLocalService(
    client,
    new SaleToPoiMessageSerializer(),
    new SaleToPoiMessageSecuredEncryptor(),
    new SaleToPoiMessageSecuredSerializer()
);
// Asynchronous call (preferred)
var saleToPOIResponse = await terminalApiLocalService.RequestEncryptedAsync(paymentRequest, encryptionCredentialDetails, new CancellationToken()); // Pass cancellation token or create a new one.
// Synchronous (blocking) call
//var saleToPOIResponse = terminalApiLocalService.RequestEncrypted(paymentRequest, encryptionCredentialDetails);
```
With `new Client(config)`, local terminal calls automatically use a separate `HttpClient` that checks Adyen's terminal certificate, while cloud calls use standard OS validation. Install Adyen's root certificate first (see the caution below).

`ConfigureHttpMessageHandler` no longer adds this check. If you pass your own `HttpClient` for a local terminal, attach the callback yourself and use it only for the local terminal:
```csharp
using Adyen.HttpClient;

var handler = new System.Net.Http.HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (message, certificate, chain, errors) =>
        HttpClientExtensions.ServerCertificateValidationCallback(message, certificate, chain, errors, config.Environment)
};
var client = new Client(config, new System.Net.Http.HttpClient(handler));
```

Alternatively one can use the local terminal API without encryption. This is only allowed in the TEST environment and in order for this to work one has to remove any encryption details from the Customer Area.
When sending requests to a local (unknown) endpoint, you may run into `System.Net.Http.HttpRequestException: The SSL connection could not be established` due to certificate issues. 
For **local** testing purposes, developers can override the `System.Net.Http.HttpClientHandler` and always returns `true` when validating the certificate. 

> [!CAUTION] Follow the guide in the [Adyen documentation](https://docs.adyen.com/point-of-sale/design-your-integration/choose-your-architecture/local/#install-root-cert) to install the root certificate on TEST and on LIVE.

```csharp
using Adyen;
using Adyen.Security;

// Override the HttpClientHandler to always return true, for LOCAL TESTING PURPOSES, NEVER run this on live. 
var handler = new System.Net.Http.HttpClientHandler { ServerCertificateCustomValidationCallback = (message, certificate2, arg3, arg4) => true };
var client = new Client(config, new System.Net.Http.HttpClient(handler));

ITerminalApiLocalService terminalApiLocalService = new TerminalApiLocalService(client, new SaleToPoiMessageSerializer(), new SaleToPoiMessageSecuredEncryptor(), new SaleToPoiMessageSecuredSerializer());
SaleToPOIResponse response = await terminalApiLocalService.RequestEncryptedAsync(PaymentRequest());
PaymentResponse paymentResponse = response.MessagePayload as PaymentResponse;
Console.WriteLine(paymentResponse?.Response?.Result);
```

To parse a terminal API notification with a `SaleToPOIRequest` root property containing `DisplayRequest` or `EventNotification`, use the following custom deserializer. Use `Deserialize()` for messages with a `SaleToPOIResponse` root property.
```csharp
var serializer = new SaleToPoiMessageSerializer();
var saleToPoiRequest = serializer.DeserializeNotification(your_terminal_notification);
```
Note that the `AdditionalResponse` field, when performing a CardAcquisition request could be either a `based64 encoded`-string or `key-value`-pair. You can use the `CardAcquisitionUtil.AdditionalResponse(...)`-function to deserialize it. 
```csharp
AdditionalResponse additionalResponse = CardAcquisitionUtil.AdditionalResponse(jsonString);
```

### Parsing webhooks
The library supports three categories of webhooks, each with a different handler and HMAC validation approach.

#### 1. Payment webhooks
Payment webhooks (classic notifications) use `IWebhooksHandler`. HMAC validation here takes a `NotificationRequestItem` object.
```csharp
using Adyen.Webhooks.Models;
using Adyen.Webhooks.Handlers;
using Adyen.Webhooks.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

IHost host = Host.CreateDefaultBuilder()
    .ConfigureWebhooks(
        (context, services, config) =>
        {
            config.ConfigureAdyenOptions(options =>
            {
                options.AdyenHmacKey = context.Configuration["ADYEN_HMAC_KEY"];
            });
            services.AddWebhooksHandler();
        })
    .Build();

var handler = host.Services.GetRequiredService<IWebhooksHandler>();
NotificationRequest notificationRequest = handler.DeserializeNotificationRequest(json);

foreach (NotificationRequestItem item in notificationRequest.NotificationItems)
{
    if (handler.IsValidHmacSignature(item))
    {
        // Your logic here based on the notification item
    }
}
```

#### 2. Platform webhooks
Platform webhooks (e.g. Authentication, Configuration, Balance, Transfer, Tokenization webhooks) use dedicated handlers per webhook type. HMAC validation takes the **raw JSON string** — the same bytes as received in the HTTP request body.

> **Important:** Do **not** use ASP.NET Core automatic model binding (e.g. `[FromBody] MyWebhookRequest`) for these endpoints. Re-serializing a deserialized object may produce different JSON and invalidate the signature. Read the raw request body manually instead:
> ```csharp
> [HttpPost("api/webhooks/tokenization")]
> public async Task<IActionResult> ProcessTokenizationWebhook()
> {
>     using var reader = new StreamReader(Request.Body);
>     string json = await reader.ReadToEndAsync();
>
>     if (!_handler.IsValidHmacSignature(json, Request.Headers["HmacSignature"]))
>         return Unauthorized();
>
>     TokenizationDisabledDetailsNotificationRequest r =
>         _handler.DeserializeTokenizationDisabledDetailsNotificationRequest(json);
>     // Your logic here
> }
> ```

Example using Authentication webhooks (`AcsWebhooks`):
```csharp
using Adyen.AcsWebhooks.Models;
using Adyen.AcsWebhooks.Handlers;
using Adyen.AcsWebhooks.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

IHost host = Host.CreateDefaultBuilder()
    .ConfigureAcsWebhooks(
        (context, services, config) =>
        {
            config.ConfigureAdyenOptions(options =>
            {
                options.AdyenHmacKey = context.Configuration["ADYEN_HMAC_KEY"];
            });
            services.AddAcsWebhooksHandler();
        })
    .Build();

var handler = host.Services.GetRequiredService<IAcsWebhooksHandler>();

// webhookPayload is the raw JSON string from the HTTP request body
if (handler.IsValidHmacSignature(webhookPayload, "hmacSignature from header"))
{
    AuthenticationNotificationRequest r = handler.DeserializeAuthenticationNotificationRequest(webhookPayload);
    // Your logic here based on the deserialized webhook
}
```

#### 3. Management webhooks
Management webhooks follow the same raw-JSON HMAC validation approach as platform webhooks:
```csharp
using Adyen.ManagementWebhooks.Extensions;
using Adyen.ManagementWebhooks.Models;
using Adyen.ManagementWebhooks.Handlers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

IHost host = Host.CreateDefaultBuilder()
    .ConfigureManagementWebhooks(
        (context, services, config) =>
        {
            config.ConfigureAdyenOptions(options =>
            {
                options.AdyenHmacKey = context.Configuration["ADYEN_HMAC_KEY"];
            });
            services.AddManagementWebhooksHandler();
        })
    .Build();

var handler = host.Services.GetRequiredService<IManagementWebhooksHandler>();

// webhookPayload is the raw JSON string from the HTTP request body
if (handler.IsValidHmacSignature(webhookPayload, "hmacSignature from header"))
{
    MerchantCreatedNotificationRequest r = handler.DeserializeMerchantCreatedNotificationRequest(webhookPayload);
    // Your logic here based on the deserialized webhook
}
```

## Feedback
We value your input! Help us enhance our API Libraries and improve the integration experience by providing your feedback. Please take a moment to fill out [our feedback form](https://forms.gle/A4EERrR6CWgKWe5r9) to share your thoughts, suggestions or ideas. 

## Contributing
We encourage you to contribute to this repository, so everyone can benefit from new features, bug fixes, and any other improvements.
Have a look at our [contributing guidelines](/CONTRIBUTING.md) to find out how to raise a pull request.

## Support
If you have a feature request, or spotted a bug or a technical problem, [create an issue here](https://github.com/Adyen/adyen-dotnet-api-library/issues/new/choose).

For other questions, [contact our Support Team](https://www.adyen.help/hc/en-us/requests/new?ticket_form_id=360000705420).

## Licence
This repository is available under the [MIT license](/LICENSE).

## See also
* [Adyen .NET Integration Examples](https://github.com/adyen-examples/adyen-dotnet-online-payments/)
* [Adyen Docs](https://docs.adyen.com/)
* [API Explorer](https://docs.adyen.com/api-explorer/)

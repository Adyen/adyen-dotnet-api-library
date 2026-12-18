using System.Text.Json;
using Adyen.BalancePlatform.Client;
using Adyen.BalancePlatform.Extensions;
using Adyen.Core.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Adyen.BalancePlatform.Models;
using Adyen.BalancePlatform.Services;
using System.Net;
using Adyen.Core.Client;

namespace Adyen.Test.BalancePlatform.SCAAssociationManagement
{
    [TestClass]
    public class SCAAssociationManagementServiceTest
    {
        [TestMethod]
        public async Task Given_ApproveAssociationRequestWithWWWAuthenticate_SendsCorrectRequest()
        {
            var requestJson = TestUtilities.GetTestFileContent("mocks/balanceplatform/ApproveAssociationRequest.json");
            string? sentHeader = null;
            Task<string>? sentBody = null;
            int requests = 0;
            var handler = new MockDelegatingHandler(message =>
            {
                requests++;
                sentHeader = message.Headers.GetValues("WWW-Authenticate").Single();
                sentBody = message.Content!.ReadAsStringAsync();
                var unauthorized = new HttpResponseMessage(HttpStatusCode.Unauthorized)
                {
                    Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                };
                unauthorized.Headers.Add("sdkInput", "dummy_sdk_input_string");
                return unauthorized;
            });

            using var host = Host.CreateDefaultBuilder()
                .ConfigureBalancePlatform((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options => options.Environment = AdyenEnvironment.Test);
                    services.AddSCAAssociationManagementService(httpClientBuilderOptions: builder =>
                        builder.ConfigurePrimaryHttpMessageHandler(() => handler));
                })
                .Build();
            var options = host.Services.GetRequiredService<JsonSerializerOptionsProvider>().Options;
            var service = host.Services.GetRequiredService<SCAAssociationManagementService>();
            var request = JsonSerializer.Deserialize<ApproveAssociationRequest>(requestJson, options)!;
            var requestOptions = new RequestOptions();
            requestOptions.AddWWWAuthenticateHeader("TestAuthValue");

            var response = await service.ApproveAssociationAsync(request, requestOptions);

            Assert.AreEqual(1, requests);
            Assert.AreEqual("TestAuthValue", sentHeader);
            Assert.IsNotNull(sentBody);
            var sent = JsonSerializer.Deserialize<ApproveAssociationRequest>(await sentBody, options)!;
            Assert.AreEqual(request.EntityId, sent.EntityId);
            Assert.AreEqual(request.EntityType, sent.EntityType);
            CollectionAssert.AreEqual(request.ScaDeviceIds.ToArray(), sent.ScaDeviceIds.ToArray());
            Assert.IsTrue(response.IsUnauthorized);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.AreEqual("dummy_sdk_input_string", response.Headers.GetValues("sdkInput").Single());
            Assert.IsNotNull(response.Unauthorized());
        }
    }
}
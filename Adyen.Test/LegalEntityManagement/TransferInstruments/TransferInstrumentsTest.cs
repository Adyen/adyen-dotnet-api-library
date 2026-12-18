using System.Net;
using Adyen.Core;
using Adyen.Core.Options;
using Adyen.Core.Client;
using Adyen.LegalEntityManagement.Extensions;
using Adyen.LegalEntityManagement.Models;
using Adyen.LegalEntityManagement.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.LegalEntityManagement.TransferInstruments
{
    [TestClass]
    public class TransferInstrumentsTest
    {
        private readonly HttpResponseMessage _response = new(HttpStatusCode.OK);
        private readonly TransferInstrumentsService _transferInstrumentsService;

        public TransferInstrumentsTest()
        {
            IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureLegalEntityManagement((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                    });
                    services.AddTransferInstrumentsService(httpClientBuilderOptions: builder =>
                        builder.ConfigurePrimaryHttpMessageHandler(() => new MockDelegatingHandler(_ => _response)));
                })
                .Build();
            _transferInstrumentsService = testHost.Services.GetRequiredService<TransferInstrumentsService>();
        }

        [TestMethod]
        public async Task CreateTransferInstrumentAsyncTest()
        {
            // Arrange
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/TransferInstrument.json");
            var transferInstrumentInfo = new TransferInstrumentInfo();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _transferInstrumentsService.CreateTransferInstrumentAsync(new Option<TransferInstrumentInfo>(transferInstrumentInfo), new RequestOptions().AddxRequestedVerificationCodeHeader("x-requested-verification-code"), CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var transferInstrument = response.Ok();
            Assert.IsNotNull(transferInstrument);
            Assert.AreEqual("SE576BH223222F5GJVKHH6BDT", transferInstrument.Id);
            Assert.AreEqual("LE322KH223222D5GG4C9J83RN", transferInstrument.LegalEntityId);
        }

        [TestMethod]
        public async Task GetTransferInstrumentAsyncTest()
        {
            // Arrange
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/TransferInstrument.json");
            var transferInstrumentId = "SE576BH223222F5GJVKHH6BDT";

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _transferInstrumentsService.GetTransferInstrumentAsync(transferInstrumentId, new RequestOptions(), CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var transferInstrument = response.Ok();
            Assert.IsNotNull(transferInstrument);
            Assert.AreEqual(transferInstrumentId, transferInstrument.Id);
        }

        [TestMethod]
        public async Task UpdateTransferInstrumentAsyncTest()
        {
            // Arrange
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/TransferInstrument.json");
            var transferInstrumentId = "SE576BH223222F5GJVKHH6BDT";
            var transferInstrumentInfo = new TransferInstrumentInfo();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _transferInstrumentsService.UpdateTransferInstrumentAsync(transferInstrumentId, new Option<TransferInstrumentInfo>(transferInstrumentInfo), new RequestOptions().AddxRequestedVerificationCodeHeader("x-requested-verification-code"), CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var transferInstrument = response.Ok();
            Assert.IsNotNull(transferInstrument);
            Assert.AreEqual(transferInstrumentId, transferInstrument.Id);
        }

        [TestMethod]
        public async Task DeleteTransferInstrumentAsyncTest()
        {
            // Arrange
            var transferInstrumentId = "SE576BH223222F5GJVKHH6BDT";

            _response.StatusCode = HttpStatusCode.NoContent;

            // Act
            var response = await _transferInstrumentsService.DeleteTransferInstrumentAsync(transferInstrumentId);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
            Assert.IsTrue(response.IsNoContent);
        }
    }
}

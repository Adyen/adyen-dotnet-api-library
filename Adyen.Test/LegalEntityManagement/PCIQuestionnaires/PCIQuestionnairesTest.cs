using System.Net;
using Adyen.Core;
using Adyen.Core.Options;
using Adyen.LegalEntityManagement.Extensions;
using Adyen.LegalEntityManagement.Models;
using Adyen.LegalEntityManagement.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.LegalEntityManagement.PCIQuestionnaires
{
    [TestClass]
    public class PCIQuestionnairesTest
    {
        private readonly HttpResponseMessage _response = new(HttpStatusCode.OK);
        private readonly PCIQuestionnairesService _pciQuestionnairesService;

        public PCIQuestionnairesTest()
        {
            IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureLegalEntityManagement((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                    });
                    services.AddPCIQuestionnairesService(httpClientBuilderOptions: builder =>
                        builder.ConfigurePrimaryHttpMessageHandler(() => new MockDelegatingHandler(_ => _response)));
                })
                .Build();
            _pciQuestionnairesService = testHost.Services.GetRequiredService<PCIQuestionnairesService>();
        }

        [TestMethod]
        public async Task CalculatePciStatusOfLegalEntityAsyncTest()
        {
            // Arrange
            var json = "{\"signingRequired\": true}";
            var legalEntityId = "LE123";
            var request = new CalculatePciStatusRequest();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _pciQuestionnairesService.CalculatePciStatusOfLegalEntityAsync(legalEntityId, new Option<CalculatePciStatusRequest>(request));

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.IsTrue(result.SigningRequired);
        }

        [TestMethod]
        public async Task GeneratePciQuestionnaireAsyncTest()
        {
            // Arrange
            var json = "{\n  \"content\": \"dGVzdA==\",\n  \"language\": \"fr\",\n  \"pciTemplateReferences\": [\n    \"PCIT-T7KC6VGL\",\n    \"PCIT-PKB6DKS4\"\n  ]\n}";
            var legalEntityId = "LE123";
            var request = new GeneratePciDescriptionRequest();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _pciQuestionnairesService.GeneratePciQuestionnaireAsync(legalEntityId, new Option<GeneratePciDescriptionRequest>(request));

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual("fr", result.Language);
            Assert.AreEqual(2, result.PciTemplateReferences.Count);
        }

        [TestMethod]
        public async Task GetPciQuestionnaireAsyncTest()
        {
            // Arrange
            var json = "{\n  \"content\": \"dGVzdA==\",\n  \"createdAt\": \"2023-03-02T17:54:19.538365Z\",\n  \"id\": \"PCID422GZ22322565HHMH48CW63CPH\",\n  \"validUntil\": \"2024-03-01T17:54:19.538365Z\"\n}";
            var legalEntityId = "LE123";
            var pciId = "PCI123";

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _pciQuestionnairesService.GetPciQuestionnaireAsync(legalEntityId, pciId);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual("PCID422GZ22322565HHMH48CW63CPH", result.Id);
        }

        [TestMethod]
        public async Task GetPciQuestionnaireDetailsAsyncTest()
        {
            // Arrange
            var json = "{\n  \"data\": [\n    {\n      \"createdAt\": \"2023-03-02T17:54:19.538365Z\",\n      \"id\": \"PCID422GZ22322565HHMH48CW63CPH\",\n      \"validUntil\": \"2024-03-01T17:54:19.538365Z\"\n    },\n    {\n      \"createdAt\": \"2023-03-02T17:54:19.538365Z\",\n      \"id\": \"PCID422GZ22322565HHMH49CW75Z9H\",\n      \"validUntil\": \"2024-03-01T17:54:19.538365Z\"\n    }\n  ]\n}";
            var legalEntityId = "LE123";

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _pciQuestionnairesService.GetPciQuestionnaireDetailsAsync(legalEntityId);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(2, result.Data.Count);
        }

        [TestMethod]
        public async Task SignPciQuestionnaireAsyncTest()
        {
            // Arrange
            var json = "{\n  \"pciQuestionnaireIds\": [\n    \"PCID422GZ22322565HHMH48CW63CPH\",\n    \"PCID422GZ22322565HHMH49CW75Z9H\"\n  ]\n}";
            var legalEntityId = "LE123";
            var request = new PciSigningRequest();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _pciQuestionnairesService.SignPciQuestionnaireAsync(legalEntityId, new Option<PciSigningRequest>(request));

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.PciQuestionnaireIds.Count);
        }
    }
}
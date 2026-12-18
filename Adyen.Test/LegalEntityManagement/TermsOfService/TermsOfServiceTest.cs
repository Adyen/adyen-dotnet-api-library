using System.Net;
using Adyen.Core;
using Adyen.Core.Options;
using Adyen.LegalEntityManagement.Extensions;
using Adyen.LegalEntityManagement.Models;
using Adyen.LegalEntityManagement.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.LegalEntityManagement.TermsOfService
{
    [TestClass]
    public class TermsOfServiceTest
    {
        private readonly HttpResponseMessage _response = new(HttpStatusCode.OK);
        private readonly TermsOfServiceService _termsOfServiceService;

        public TermsOfServiceTest()
        {
            IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureLegalEntityManagement((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                    });
                    services.AddTermsOfServiceService(httpClientBuilderOptions: builder =>
                        builder.ConfigurePrimaryHttpMessageHandler(() => new MockDelegatingHandler(_ => _response)));
                })
                .Build();
            _termsOfServiceService = testHost.Services.GetRequiredService<TermsOfServiceService>();
        }

        [TestMethod]
        public async Task AcceptTermsOfServiceAsyncTest()
        {
            // Arrange
            var json = "{\"id\":\"TOS123\",\"type\":\"adyenIssuing\",\"acceptedBy\":\"user\",\"acceptedFor\":\"LE123\"}";
            var legalEntityId = "LE123";
            var tosDocumentId = "TOSDOC123";
            var request = new AcceptTermsOfServiceRequest();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _termsOfServiceService.AcceptTermsOfServiceAsync(legalEntityId, tosDocumentId, new Option<AcceptTermsOfServiceRequest>(request));

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual("TOS123", result.Id);
        }

        [TestMethod]
        public async Task GetAcceptedTermsOfServiceDocumentAsyncTest()
        {
            // Arrange
            var json = "{\"id\":\"LE123\", \"document\":\"document-content\"}";
            var legalEntityId = "LE123";
            var tosAcceptanceRef = "TOSREF123";

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _termsOfServiceService.GetAcceptedTermsOfServiceDocumentAsync(legalEntityId, tosAcceptanceRef, "JSON");

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual("LE123", result.Id);
        }

        [TestMethod]
        public async Task GetTermsOfServiceDocumentAsyncTest()
        {
            // Arrange
            var json = "{\"id\":\"LE123\", \"document\":\"document-content\"}";
            var legalEntityId = "LE123";
            var request = new GetTermsOfServiceDocumentRequest();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _termsOfServiceService.GetTermsOfServiceDocumentAsync(legalEntityId, new Option<GetTermsOfServiceDocumentRequest>(request));

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual("LE123", result.Id);
        }

        [TestMethod]
        public async Task GetTermsOfServiceInformationForLegalEntityAsyncTest()
        {
            // Arrange
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/TermsOfServiceStatus.json");
            var legalEntityId = "LE123";

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _termsOfServiceService.GetTermsOfServiceInformationForLegalEntityAsync(legalEntityId);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Data.Count);
        }

        [TestMethod]
        public async Task GetTermsOfServiceStatusAsyncTest()
        {
            // Arrange
            var json = "{\"termsOfServiceTypes\":[\"adyenIssuing\"]}";
            var legalEntityId = "LE123";

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await _termsOfServiceService.GetTermsOfServiceStatusAsync(legalEntityId);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Ok();
            Assert.IsNotNull(result);
            Assert.AreEqual(1, response.Ok().TermsOfServiceTypes.Count);
        }
    }
}

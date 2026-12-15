using System.Net;
using System.Text.Json;
using Adyen.Core;
using Adyen.Core.Client;
using Adyen.Core.Options;
using Adyen.LegalEntityManagement.Extensions;
using Adyen.LegalEntityManagement.Models;
using Adyen.LegalEntityManagement.Services;
using Adyen.LegalEntityManagement.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.LegalEntityManagement.Documents
{
    [TestClass]
    public class DocumentTest
    {
        private readonly JsonSerializerOptionsProvider _jsonSerializerOptionsProvider;
        private readonly HttpResponseMessage _response = new(HttpStatusCode.OK);
        private readonly DocumentsService _documentsService;
        
        public DocumentTest()
        {
            IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureLegalEntityManagement((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                    });
                    services.AddDocumentsService(httpClientBuilderOptions: builder =>
                        builder.ConfigurePrimaryHttpMessageHandler(() => new MockDelegatingHandler(_ => _response)));
                })
                .Build();
            _jsonSerializerOptionsProvider = testHost.Services.GetRequiredService<JsonSerializerOptionsProvider>();
            _documentsService = testHost.Services.GetRequiredService<DocumentsService>();
        }

        /// <summary>
        /// Test deserializeDocument
        /// </summary>
        [TestMethod]
        public async Task DeserializeDocument()
        {
            // Arrange
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/Document.json");

            // Act
            var result = JsonSerializer.Deserialize<Document>(json, _jsonSerializerOptionsProvider.Options);

            // Assert
            Assert.IsNotNull(result);
        }
        
        /// <summary>
        /// Test UpdateDocument
        /// </summary>
        [TestMethod]
        public async Task UpdateDocument()
        {
            
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/Document.json");
            var document = new Document
            {
                Attachment = new Attachment()
            };
            
            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            IUpdateDocumentApiResponse response = await _documentsService.UpdateDocumentAsync("DOC01234", document, new RequestOptions(), CancellationToken.None);
            
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Document.TypeEnum.DriversLicense, response.Ok().Type);
        }
        
        /// <summary>
        /// Test UploadDocumentForVerificationChecksAsync
        /// </summary>
        [TestMethod]
        public async Task UploadDocumentForVerificationChecksAsyncTest()
        {
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/Document.json");
            var document = new Document
            {
                Attachment = new Attachment()
            };
            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            IUploadDocumentForVerificationChecksApiResponse response = await _documentsService.UploadDocumentForVerificationChecksAsync(new Option<Document>(document), new RequestOptions().AddxRequestedVerificationCodeHeader("xRequestedVerificationCode"), CancellationToken.None);
            
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Document.TypeEnum.DriversLicense, response.Ok().Type);
        }
        
        /// <summary>
        /// Test DeleteDocumentAsync
        /// </summary>
        [TestMethod]
        public async Task DeleteDocumentAsyncTest()
        {
            var documentId = "DOC01234";
            _response.StatusCode = HttpStatusCode.NoContent;
            
            IDeleteDocumentApiResponse response = await _documentsService.DeleteDocumentAsync(documentId);
            
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
            Assert.IsTrue(response.IsNoContent);
        }
        
    }
}

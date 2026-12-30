using System.Net;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class ClientCertificatesCompanyLevelServiceTest
    {
        private const string CompanyId = "company/1";
        private const string CertificatesPath = "/v3/companies/company%2F1/clientCertificates";

        // The certificate fixtures hold inert strings for SDK mapping tests, not a real CSR or certificate.
        private static string Mock(string name) => ManagementMocks.Read("client-certificates/" + name);

        [TestMethod]
        public async Task Given_CertificateSigningRequest_When_GenerateClientCertificate_Then_SendsCsrAndReturnsChain()
        {
            // Arrange
            string certificateJson = Mock("client-certificate.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.Created, certificateJson);
            var service = mock.Service<IClientCertificatesCompanyLevelService>();
            var request = new ClientCertificateRequest
            {
                ApiCredential = "credential-1",
                CertificateSigningRequest = "TEST-ONLY-CERTIFICATE-SIGNING-REQUEST"
            };

            // Act
            var response = await service.GenerateClientCertificateAsync(CompanyId, request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, CertificatesPath, Mock("generate-request.json"));
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            Assert.IsTrue(response.TryDeserializeCreatedResponse(out var certificate));
            Assert.AreEqual("certificate-1", certificate.Id);
            Assert.AreEqual(2, certificate.CaChain.Count);
            ManagementAssert.Json(certificateJson, mock.Serialize(certificate));
        }

        [TestMethod]
        [DataRow("list.json", 1)]
        [DataRow("list-empty.json", 0)]
        public async Task Given_Certificates_When_ListClientCertificates_Then_ReturnsSearchResponse(string fixture, int expectedCount)
        {
            // Arrange
            string body = Mock(fixture);
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, body);
            var service = mock.Service<IClientCertificatesCompanyLevelService>();

            // Act
            var response = await service.ListClientCertificatesAsync(CompanyId);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, CertificatesPath);
            ManagementAssert.NoQuery(request);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            Assert.AreEqual(expectedCount, result.Data.Count);
            ManagementAssert.Json(body, mock.Serialize(result));
        }

        [TestMethod]
        public async Task Given_Rfc7807Error_When_GenerateClientCertificate_Then_StatusAndErrorBodyArePreserved()
        {
            // Arrange
            string errorJson = Mock("error-422.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.UnprocessableEntity, errorJson);
            var service = mock.Service<IClientCertificatesCompanyLevelService>();

            // Act
            var response = await service.GenerateClientCertificateAsync(CompanyId,
                new ClientCertificateRequest { ApiCredential = "credential-1", CertificateSigningRequest = "TEST-ONLY-CERTIFICATE-SIGNING-REQUEST" });

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, CertificatesPath);
            Assert.AreEqual(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.IsTrue(response.IsUnprocessableContent);
            Assert.AreEqual(errorJson, response.RawContent);
            Assert.IsFalse(response.TryDeserializeCreatedResponse(out _));
            Assert.IsTrue(response.TryDeserializeUnprocessableContentResponse(out var error));
            Assert.AreEqual("30_100", error.ErrorCode);
            Assert.AreEqual(422, error.Status);
            Assert.AreEqual("Invalid value", error.InvalidFields[0].Message);
            ManagementAssert.Json(errorJson, mock.Serialize(error));
        }
    }
}

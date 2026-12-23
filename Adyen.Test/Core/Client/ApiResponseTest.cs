using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Adyen.Core.Client;

namespace Adyen.Test.Core.Client
{
    [TestClass]
    public class ApiResponseTests
    {
        private HttpRequestMessage CreateRequest(string? uri = "https://adyen.com")
            => new HttpRequestMessage(HttpMethod.Get, uri);

        private HttpResponseMessage CreateResponse(HttpStatusCode statusCode, string reasonPhrase = "")
            => new HttpResponseMessage(statusCode)
            {
                ReasonPhrase = reasonPhrase
            };

        [TestMethod]
        [DataRow(HttpStatusCode.OK, true)]
        [DataRow(HttpStatusCode.Created, true)]
        [DataRow(HttpStatusCode.Accepted, true)]
        [DataRow(HttpStatusCode.BadRequest, false)]
        [DataRow(HttpStatusCode.Unauthorized, false)]
        [DataRow(HttpStatusCode.Forbidden, false)]
        [DataRow(HttpStatusCode.NotFound, false)]
        [DataRow(HttpStatusCode.TooManyRequests, false)]
        [DataRow(HttpStatusCode.UnprocessableEntity, false)]
        [DataRow(HttpStatusCode.InternalServerError, false)]
        [DataRow(HttpStatusCode.ServiceUnavailable, false)]
        public async Task Given_ApiResponse_When_SuccessStatusCode_Then_Result_ShouldMatchHttpResponseMessage(HttpStatusCode code, bool expected)
        {
            // Arrange
            // Act
            var response = new ApiResponse(CreateRequest(), CreateResponse(code), "", "/", DateTime.UtcNow, new JsonSerializerOptions());
            // Assert
            Assert.AreEqual(expected, response.IsSuccessStatusCode);
        }

        [TestMethod]
        public async Task Given_ApiResponse_When_Properties_Are_Set_Then_Object_Should_Return_Correct_Values()
        {
            // Arrange
            var request = CreateRequest("https://adyen.com/");
            
            // Act
            var responseMessage = CreateResponse(HttpStatusCode.Accepted, "Accepted");
            var apiResponse = new ApiResponse(request, responseMessage, "{\"key\":\"value\"}", "/path", DateTime.UtcNow, new JsonSerializerOptions());

            // Assert
            Assert.AreEqual(responseMessage.StatusCode, apiResponse.StatusCode);
            Assert.AreEqual(responseMessage.ReasonPhrase, apiResponse.ReasonPhrase);
            Assert.AreEqual(request.RequestUri, apiResponse.RequestUri);
            Assert.AreEqual("/path", apiResponse.Path);
            Assert.IsNotNull(apiResponse.Headers);
            Assert.AreEqual("{\"key\":\"value\"}", apiResponse.RawContent);
            Assert.IsNull(apiResponse.ContentStream);
        }

        [TestMethod]
        public async Task Given_ApiResponse_When_ContentStream_Is_Set_Then_Return_ContentStream_And_Empty_RawContent()
        {
            // Arrange
            var request = CreateRequest();
            var responseMessage = CreateResponse(HttpStatusCode.OK);
            
            // Act
            var stream = new MemoryStream(new byte[] { 1, 2, 3 });
            var apiResponse = new ApiResponse(request, responseMessage, stream, "/stream", DateTime.UtcNow, new JsonSerializerOptions());

            // Assert
            Assert.AreEqual(stream, apiResponse.ContentStream);
            Assert.AreEqual(string.Empty, apiResponse.RawContent);
        }

        private class TestApiResponse<T> : ApiResponse,
            IOk<T>, ICreated<T>, IAccepted<T>,
            IBadRequest<T>, IUnauthorized<T>, IForbidden<T>, ITooManyRequests<T>, INotFound<T>, IUnprocessableContent<T>, IInternalServerError<T>, IServiceUnavailable<T>,
            IConflict<T>, IMethodNotAllowed<T>, IRequestTimeout<T>, IGone<T>, IPreconditionFailed<T>,
            IContentTooLarge<T>, IUnsupportedMediaType<T>, INotImplemented<T>, IBadGateway<T>, IGatewayTimeout<T>
        {
            public TestApiResponse(HttpRequestMessage message, HttpResponseMessage response, string raw, string path, DateTime requested, JsonSerializerOptions opts)
                : base(message, response, raw, path, requested, opts) { }

            private T DeserializeRaw() => JsonSerializer.Deserialize<T>(RawContent, _jsonSerializerOptions)!;

            private bool TryDeserializeRaw(out T? result)
            {
                result = string.IsNullOrEmpty(RawContent) ? default : DeserializeRaw();
                return result != null;
            }

            public T Ok() => DeserializeRaw();
            public bool TryDeserializeOkResponse(out T? result) => TryDeserializeRaw(out result);

            public T Created() => DeserializeRaw();
            public bool TryDeserializeCreatedResponse(out T? result) => TryDeserializeRaw(out result);

            public T Accepted() => DeserializeRaw();
            public bool TryDeserializeAcceptedResponse(out T? result) => TryDeserializeRaw(out result);

            public T BadRequest() => DeserializeRaw();
            public bool TryDeserializeBadRequestResponse(out T? result) => TryDeserializeRaw(out result);

            public T Unauthorized() => DeserializeRaw();
            public bool TryDeserializeUnauthorizedResponse(out T? result) => TryDeserializeRaw(out result);

            public T Forbidden() => DeserializeRaw();
            public bool TryDeserializeForbiddenResponse(out T? result) => TryDeserializeRaw(out result);

            public T TooManyRequests() => DeserializeRaw();
            public bool TryDeserializeTooManyRequestsResponse(out T? result) => TryDeserializeRaw(out result);

            public T NotFound() => DeserializeRaw();
            public bool TryDeserializeNotFoundResponse(out T? result) => TryDeserializeRaw(out result);

            public T UnprocessableContent() => DeserializeRaw();
            public bool TryDeserializeUnprocessableContentResponse(out T? result) => TryDeserializeRaw(out result);

            public T InternalServerError() => DeserializeRaw();
            public bool TryDeserializeInternalServerErrorResponse(out T? result) => TryDeserializeRaw(out result);

            public T ServiceUnavailable() => DeserializeRaw();
            public bool TryDeserializeServiceUnavailableResponse(out T? result) => TryDeserializeRaw(out result);

            public T Conflict() => DeserializeRaw();
            public bool TryDeserializeConflictResponse(out T? result) => TryDeserializeRaw(out result);

            public T MethodNotAllowed() => DeserializeRaw();
            public bool TryDeserializeMethodNotAllowedResponse(out T? result) => TryDeserializeRaw(out result);

            public T RequestTimeout() => DeserializeRaw();
            public bool TryDeserializeRequestTimeoutResponse(out T? result) => TryDeserializeRaw(out result);

            public T Gone() => DeserializeRaw();
            public bool TryDeserializeGoneResponse(out T? result) => TryDeserializeRaw(out result);

            public T PreconditionFailed() => DeserializeRaw();
            public bool TryDeserializePreconditionFailedResponse(out T? result) => TryDeserializeRaw(out result);

            public T ContentTooLarge() => DeserializeRaw();
            public bool TryDeserializeContentTooLargeResponse(out T? result) => TryDeserializeRaw(out result);

            public T UnsupportedMediaType() => DeserializeRaw();
            public bool TryDeserializeUnsupportedMediaTypeResponse(out T? result) => TryDeserializeRaw(out result);

            public T NotImplemented() => DeserializeRaw();
            public bool TryDeserializeNotImplementedResponse(out T? result) => TryDeserializeRaw(out result);

            public T BadGateway() => DeserializeRaw();
            public bool TryDeserializeBadGatewayResponse(out T? result) => TryDeserializeRaw(out result);

            public T GatewayTimeout() => DeserializeRaw();
            public bool TryDeserializeGatewayTimeoutResponse(out T? result) => TryDeserializeRaw(out result);
        }
        
        private record TestModel(string Foo);

        [TestMethod]
        public async Task Given_ApiResponse_When_TypedResponses_Then_Deserialize_Correctly()
        {
            // Arrange
            var model = new TestModel("adyen");
            
            // Act
            string json = JsonSerializer.Serialize(model, new JsonSerializerOptions());
            TestApiResponse<TestModel> CreateTypedResponse(HttpStatusCode status) =>
                new(CreateRequest(), CreateResponse(status), json, "/path", DateTime.UtcNow, new JsonSerializerOptions());
            var response = CreateTypedResponse(HttpStatusCode.OK);

            // Assert
            Assert.AreEqual(model, response.Ok());
            Assert.IsTrue(response.TryDeserializeOkResponse(out var okResult));
            Assert.AreEqual(model, okResult);

            Assert.AreEqual(model, response.Created());
            Assert.IsTrue(response.TryDeserializeCreatedResponse(out var createdResult));
            Assert.AreEqual(model, createdResult);

            Assert.AreEqual(model, response.Accepted());
            Assert.IsTrue(response.TryDeserializeAcceptedResponse(out var acceptedResult));
            Assert.AreEqual(model, acceptedResult);

            Assert.AreEqual(model, response.BadRequest());
            Assert.IsTrue(response.TryDeserializeBadRequestResponse(out var badResult));
            Assert.AreEqual(model, badResult);

            Assert.AreEqual(model, response.Unauthorized());
            Assert.IsTrue(response.TryDeserializeUnauthorizedResponse(out var unAuthResult));
            Assert.AreEqual(model, unAuthResult);

            Assert.AreEqual(model, response.Forbidden());
            Assert.IsTrue(response.TryDeserializeForbiddenResponse(out var forbiddenResult));
            Assert.AreEqual(model, forbiddenResult);

            Assert.AreEqual(model, response.TooManyRequests());
            Assert.IsTrue(response.TryDeserializeTooManyRequestsResponse(out var tooManyResult));
            Assert.AreEqual(model, tooManyResult);

            Assert.AreEqual(model, response.NotFound());
            Assert.IsTrue(response.TryDeserializeNotFoundResponse(out var notFoundResult));
            Assert.AreEqual(model, notFoundResult);

            Assert.AreEqual(model, response.UnprocessableContent());
            Assert.IsTrue(response.TryDeserializeUnprocessableContentResponse(out var unprocessableResult));
            Assert.AreEqual(model, unprocessableResult);

            Assert.AreEqual(model, response.InternalServerError());
            Assert.IsTrue(response.TryDeserializeInternalServerErrorResponse(out var internalResult));
            Assert.AreEqual(model, internalResult);

            Assert.AreEqual(model, response.ServiceUnavailable());
            Assert.IsTrue(response.TryDeserializeServiceUnavailableResponse(out var serviceUnavailableResult));
            Assert.AreEqual(model, serviceUnavailableResult);

            IConflict<TestModel> conflict = CreateTypedResponse(HttpStatusCode.Conflict);
            Assert.AreEqual(model, conflict.Conflict());
            Assert.IsTrue(conflict.TryDeserializeConflictResponse(out var conflictResult));
            Assert.AreEqual(model, conflictResult);

            IMethodNotAllowed<TestModel> methodNotAllowed = CreateTypedResponse(HttpStatusCode.MethodNotAllowed);
            Assert.AreEqual(model, methodNotAllowed.MethodNotAllowed());
            Assert.IsTrue(methodNotAllowed.TryDeserializeMethodNotAllowedResponse(out var methodNotAllowedResult));
            Assert.AreEqual(model, methodNotAllowedResult);

            IRequestTimeout<TestModel> requestTimeout = CreateTypedResponse(HttpStatusCode.RequestTimeout);
            Assert.AreEqual(model, requestTimeout.RequestTimeout());
            Assert.IsTrue(requestTimeout.TryDeserializeRequestTimeoutResponse(out var requestTimeoutResult));
            Assert.AreEqual(model, requestTimeoutResult);

            IGone<TestModel> gone = CreateTypedResponse(HttpStatusCode.Gone);
            Assert.AreEqual(model, gone.Gone());
            Assert.IsTrue(gone.TryDeserializeGoneResponse(out var goneResult));
            Assert.AreEqual(model, goneResult);

            IPreconditionFailed<TestModel> preconditionFailed = CreateTypedResponse(HttpStatusCode.PreconditionFailed);
            Assert.AreEqual(model, preconditionFailed.PreconditionFailed());
            Assert.IsTrue(preconditionFailed.TryDeserializePreconditionFailedResponse(out var preconditionFailedResult));
            Assert.AreEqual(model, preconditionFailedResult);

            IContentTooLarge<TestModel> contentTooLarge = CreateTypedResponse(HttpStatusCode.RequestEntityTooLarge);
            Assert.AreEqual(model, contentTooLarge.ContentTooLarge());
            Assert.IsTrue(contentTooLarge.TryDeserializeContentTooLargeResponse(out var contentTooLargeResult));
            Assert.AreEqual(model, contentTooLargeResult);

            IUnsupportedMediaType<TestModel> unsupportedMediaType = CreateTypedResponse(HttpStatusCode.UnsupportedMediaType);
            Assert.AreEqual(model, unsupportedMediaType.UnsupportedMediaType());
            Assert.IsTrue(unsupportedMediaType.TryDeserializeUnsupportedMediaTypeResponse(out var unsupportedMediaTypeResult));
            Assert.AreEqual(model, unsupportedMediaTypeResult);

            INotImplemented<TestModel> notImplemented = CreateTypedResponse(HttpStatusCode.NotImplemented);
            Assert.AreEqual(model, notImplemented.NotImplemented());
            Assert.IsTrue(notImplemented.TryDeserializeNotImplementedResponse(out var notImplementedResult));
            Assert.AreEqual(model, notImplementedResult);

            IBadGateway<TestModel> badGateway = CreateTypedResponse(HttpStatusCode.BadGateway);
            Assert.AreEqual(model, badGateway.BadGateway());
            Assert.IsTrue(badGateway.TryDeserializeBadGatewayResponse(out var badGatewayResult));
            Assert.AreEqual(model, badGatewayResult);

            IGatewayTimeout<TestModel> gatewayTimeout = CreateTypedResponse(HttpStatusCode.GatewayTimeout);
            Assert.AreEqual(model, gatewayTimeout.GatewayTimeout());
            Assert.IsTrue(gatewayTimeout.TryDeserializeGatewayTimeoutResponse(out var gatewayTimeoutResult));
            Assert.AreEqual(model, gatewayTimeoutResult);
        }
    }
}

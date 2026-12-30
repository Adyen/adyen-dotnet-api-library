using System.Collections.Specialized;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Web;
using Adyen.Core.Options;
using Adyen.Management.Client;
using Adyen.Management.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    /// <summary>
    /// A snapshot of an outgoing request, taken before the service disposes the <see cref="HttpRequestMessage"/>.
    /// </summary>
    internal sealed class RecordedRequest
    {
        public RecordedRequest(HttpRequestMessage request)
        {
            Method = request.Method;
            Uri = request.RequestUri;
            foreach (var header in request.Headers)
                Headers[header.Key] = string.Join(",", header.Value);
            if (request.Content == null)
                return;
            ContentType = request.Content.Headers.ContentType;
            if (request.Content is MultipartFormDataContent multipart)
            {
                Parts = multipart.Select(part => new RecordedPart(
                    part.Headers.ContentDisposition?.Name?.Trim('"'),
                    part.Headers.ContentDisposition?.FileName?.Trim('"'),
                    part.Headers.ContentType?.MediaType,
                    part.ReadAsByteArrayAsync().GetAwaiter().GetResult())).ToList();
            }
            else
            {
                BodyText = request.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
        }

        public HttpMethod Method { get; }
        public Uri Uri { get; }
        public string Path => Uri.AbsolutePath;
        public NameValueCollection Query => HttpUtility.ParseQueryString(Uri.Query);
        public Dictionary<string, string> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);
        public MediaTypeHeaderValue ContentType { get; }
        public string BodyText { get; } = string.Empty;
        public IReadOnlyList<RecordedPart> Parts { get; } = Array.Empty<RecordedPart>();
    }

    internal sealed record RecordedPart(string Name, string FileName, string MediaType, byte[] Content);

    /// <summary>
    /// Hosts every Management API service against a mocked transport that records each request.
    /// </summary>
    internal sealed class ManagementHttpMock : IDisposable
    {
        public const string ApiKey = "test-api-key";

        private readonly IHost _host;

        public ManagementHttpMock(HttpStatusCode statusCode, string json = null)
        {
            HttpResponseMessage Handle(HttpRequestMessage request)
            {
                Requests.Add(new RecordedRequest(request));
                var response = new HttpResponseMessage(statusCode);
                if (json != null)
                    response.Content = new StringContent(json, Encoding.UTF8, "application/json");
                return response;
            }

            _host = Host.CreateDefaultBuilder()
                .ConfigureManagement((_, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                        options.AdyenApiKey = ApiKey;
                    });
                    services.AddAllManagementServices(httpClientBuilderOptions: builder =>
                        builder.AddHttpMessageHandler(() => new MockDelegatingHandler(Handle)));
                })
                .Build();
        }

        public List<RecordedRequest> Requests { get; } = new();

        public T Service<T>() => _host.Services.GetRequiredService<T>();

        public RecordedRequest SingleRequest()
        {
            Assert.AreEqual(1, Requests.Count, "Expected exactly one HTTP request.");
            return Requests[0];
        }

        public string Serialize<T>(T value) =>
            JsonSerializer.Serialize(value, Service<JsonSerializerOptionsProvider>().Options);

        public void Dispose() => _host.Dispose();
    }

    internal static class ManagementMocks
    {
        /// <summary>
        /// Reads a fixture from mocks/management and fills its {{token}} placeholders.
        /// </summary>
        public static string Read(string path, params (string Name, string Value)[] tokens)
        {
            string json = TestUtilities.GetTestFileContent("mocks/management/" + path);
            foreach (var (name, value) in tokens)
                json = json.Replace("{{" + name + "}}", value);
            return json;
        }
    }

    internal static class ManagementAssert
    {
        /// <summary>
        /// Asserts the verb, the escaped path, the API key, and (when given) an order-insensitive JSON body.
        /// </summary>
        public static void Request(RecordedRequest request, HttpMethod method, string path, string expectedJsonBody = null)
        {
            Assert.AreEqual(method, request.Method);
            Assert.AreEqual(path, request.Path);
            Assert.AreEqual(ManagementHttpMock.ApiKey, request.Headers["X-API-Key"]);
            if (expectedJsonBody == null)
                return;
            Assert.AreEqual("application/json", request.ContentType?.MediaType);
            Json(expectedJsonBody, request.BodyText);
        }

        public static void NoBody(RecordedRequest request)
        {
            Assert.AreEqual(string.Empty, request.BodyText, "Expected no request body.");
            Assert.AreEqual(0, request.Parts.Count, "Expected no multipart data.");
        }

        public static void NoQuery(RecordedRequest request)
        {
            Assert.AreEqual(string.Empty, request.Uri.Query, "Expected no query string.");
        }

        public static void Json(string expected, string actual)
        {
            JsonNode expectedNode = JsonNode.Parse(expected);
            JsonNode actualNode = JsonNode.Parse(actual);
            Assert.IsTrue(JsonNode.DeepEquals(expectedNode, actualNode),
                $"JSON mismatch.\nExpected: {expectedNode?.ToJsonString()}\nActual:   {actualNode?.ToJsonString()}");
        }

        public static void EmptyObject(string json)
        {
            Assert.AreEqual(0, JsonNode.Parse(json).AsObject().Count, $"Expected an empty JSON object but got: {json}");
        }
    }
}

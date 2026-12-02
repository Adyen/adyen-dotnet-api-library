using System;
using System.Net;
using System.Net.Security;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Adyen.HttpClient;
using Adyen.HttpClient.Interfaces;
using Adyen.Model;
using Adyen.Service;
using Adyen.Service.Resource.Payment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Environment = Adyen.Model.Enum.Environment;

namespace Adyen.Test
{
    [TestClass]
    public class HttpUrlConnectionClientTest
    {
        private const string LiveRoot = "Adyen Live Terminal Fleet Root";
        private const string TestRoot = "Adyen Test Terminal Fleet Root";

        [TestMethod]
        public void Given_CloudRequest_When_GetHttpWebRequest_Then_PlatformCertificateValidationIsUsed()
        {
            var client = new HttpUrlConnectionClient();
            var config = new Config { Environment = Environment.Live };

            var request = client.GetHttpWebRequest("https://checkout-live.adyen.com/v67/payments", config, false);

            Assert.IsNull(request.ServerCertificateValidationCallback);
        }

        [TestMethod]
        public void Given_LocalTerminalRequest_When_GetLocalTerminalHttpWebRequest_Then_CustomCertificateValidationIsInstalled()
        {
            var client = new HttpUrlConnectionClient();
            var config = new Config { Environment = Environment.Live };

            var request = GetLocalTerminalHttpWebRequest(client, "https://192.0.2.1:8443/nexo", config, false);

            Assert.IsNotNull(request.ServerCertificateValidationCallback);
        }

        [TestMethod]
        public void Given_TerminalApiLocal_When_Constructed_Then_LocalTerminalFlagIsSet()
        {
            var client = new Client(new Config { Environment = Environment.Live, Endpoint = "https://192.0.2.1:8443/nexo" });
            var service = new PosPaymentLocalApi(client);
            var localResource = new TerminalApiLocal(service);
            var cloudResource = new ServiceResource(service, "https://checkout-live.adyen.com", null);

            var localTerminalField = typeof(ServiceResource).GetField("_localTerminal", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(localTerminalField);
            Assert.IsTrue((bool)localTerminalField.GetValue(localResource));
            Assert.IsFalse((bool)localTerminalField.GetValue(cloudResource));
        }

        [TestMethod]
        public void Given_SslPolicyErrorsNone_When_CallbackInvoked_Then_CertificateIsAccepted()
        {
            bool result = InvokeValidationCallback(null, null, SslPolicyErrors.None, Environment.Live);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Given_NullCertificate_When_NameMismatch_Then_CertificateIsRejected()
        {
            bool result = InvokeValidationCallback(null, null, SslPolicyErrors.RemoteCertificateNameMismatch, Environment.Live);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Given_RemoteCertificateNotAvailable_When_CallbackInvoked_Then_CertificateIsRejected()
        {
            bool result = InvokeValidationCallback(null, null, SslPolicyErrors.RemoteCertificateNotAvailable, Environment.Live);

            Assert.IsFalse(result);
        }

        [TestMethod]
        [DataRow("P400-123456789.live.terminal.adyen.com", Environment.Live)]
        [DataRow("P400-12345678AB.live.terminal.adyen.com", Environment.Live)]
        [DataRow("legacy-terminal-certificate.live.terminal.adyen.com", Environment.Live)]
        [DataRow("P400-123456789.test.terminal.adyen.com", Environment.Test)]
        [DataRow("legacy-terminal-certificate.test.terminal.adyen.com", Environment.Test)]
        public void Given_TerminalCertificateIssuedByAdyenRoot_When_NameMismatch_Then_CertificateIsAccepted(string commonName, Environment environment)
        {
            string rootName = environment == Environment.Live ? LiveRoot : TestRoot;
            using (var issued = IssuedCertificate.Create(rootName, commonName))
            {
                bool result = InvokeValidationCallback(issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch, environment);

                Assert.IsTrue(result);
            }
        }

        [TestMethod]
        [DataRow("p400-123456789.live.terminal.adyen.com.attacker.example")]
        [DataRow("attacker.example.p400-123456789.live.terminal.adyen.com")]
        public void Given_CertificateContainingTerminalName_When_NameMismatch_Then_CertificateIsRejected(string commonName)
        {
            using (var issued = IssuedCertificate.Create(LiveRoot, commonName))
            {
                bool result = InvokeValidationCallback(issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch, Environment.Live);

                Assert.IsFalse(result);
            }
        }

        [TestMethod]
        [DataRow("Public CA Root", Environment.Live)]
        [DataRow(TestRoot, Environment.Live)]
        [DataRow(LiveRoot, Environment.Test)]
        public void Given_TerminalCertificateIssuedByOtherRoot_When_NameMismatch_Then_CertificateIsRejected(string rootCommonName, Environment environment)
        {
            string environmentName = environment.ToString().ToLower();
            using (var issued = IssuedCertificate.Create(rootCommonName, $"P400-123456789.{environmentName}.terminal.adyen.com"))
            {
                bool result = InvokeValidationCallback(issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch, environment);

                Assert.IsFalse(result);
            }
        }

        [TestMethod]
        public void Given_NoChain_When_NameMismatch_Then_CertificateIsRejected()
        {
            using (var issued = IssuedCertificate.Create(LiveRoot, "P400-123456789.live.terminal.adyen.com"))
            {
                bool result = InvokeValidationCallback(issued.Leaf, null, SslPolicyErrors.RemoteCertificateNameMismatch, Environment.Live);

                Assert.IsFalse(result);
            }
        }

        [TestMethod]
        public void Given_TerminalCertificateIssuedByAdyenRoot_When_ChainErrors_Then_CertificateIsRejected()
        {
            using (var issued = IssuedCertificate.Create(LiveRoot, "P400-123456789.live.terminal.adyen.com"))
            {
                bool result = InvokeValidationCallback(issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch | SslPolicyErrors.RemoteCertificateChainErrors, Environment.Live);

                Assert.IsFalse(result);
            }
        }

        [TestMethod]
        public void Given_LocalTerminalHttpWebRequest_When_InstalledCallbackInvoked_Then_ValidTerminalAcceptedAndAttackerRejected()
        {
            var client = new HttpUrlConnectionClient();
            var config = new Config { Environment = Environment.Live };
            var request = GetLocalTerminalHttpWebRequest(client, "https://192.0.2.1:8443/nexo", config, false);

            Assert.IsNotNull(request.ServerCertificateValidationCallback);
            using (var valid = IssuedCertificate.Create(LiveRoot, "P400-123456789.live.terminal.adyen.com"))
            using (var attacker = IssuedCertificate.Create("Public CA Root", "p400-123456789.live.terminal.adyen.com.attacker.example"))
            {
                Assert.IsTrue(request.ServerCertificateValidationCallback(request, valid.Leaf, valid.Chain, SslPolicyErrors.RemoteCertificateNameMismatch));
                Assert.IsFalse(request.ServerCertificateValidationCallback(request, attacker.Leaf, attacker.Chain, SslPolicyErrors.RemoteCertificateNameMismatch));
            }
        }

        [TestMethod]
        public void TerminalApiLocal_WithCustomHttpUrlConnectionClientSubclass_UsesCallerTransportSyncAndAsync()
        {
            var client = new Client(new Config
            {
                Endpoint = "https://192.0.2.1:8443/nexo",
                Environment = Environment.Test
            });
            var customClient = new CustomHttpUrlConnectionClient();
            client.HttpClient = customClient;

            var resource = new TerminalApiLocal(new TestLocalService(client));

            Assert.IsFalse(ShouldUseLocalTerminalTransport(resource, client.HttpClient));
            Assert.AreEqual("{\"sync\":true}", resource.Request("{}"));
            Assert.IsTrue(customClient.SyncCalled);

            Assert.AreEqual("{\"async\":true}", resource.RequestAsync("{}").GetAwaiter().GetResult());
            Assert.IsTrue(customClient.AsyncCalled);
        }

        [TestMethod]
        public void TerminalApiLocal_WhenDefaultClientReplacedAfterAccess_UsesCallerTransport()
        {
            var client = new Client(new Config
            {
                Endpoint = "https://192.0.2.1:8443/nexo",
                Environment = Environment.Test
            });
            var defaultClient = client.HttpClient;
            Assert.IsInstanceOfType(defaultClient, typeof(HttpUrlConnectionClient));

            var customClient = new CustomHttpUrlConnectionClient();
            client.HttpClient = customClient;

            var resource = new TerminalApiLocal(new TestLocalService(client));

            Assert.IsFalse(ShouldUseLocalTerminalTransport(resource, client.HttpClient));
            Assert.AreEqual("{\"sync\":true}", resource.Request("{}"));
            Assert.IsTrue(customClient.SyncCalled);

            Assert.AreEqual("{\"async\":true}", resource.RequestAsync("{}").GetAwaiter().GetResult());
            Assert.IsTrue(customClient.AsyncCalled);
        }

        private sealed class CustomHttpUrlConnectionClient : HttpUrlConnectionClient, IClient
        {
            public bool SyncCalled { get; private set; }
            public bool AsyncCalled { get; private set; }

            string IClient.Request(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions)
            {
                SyncCalled = true;
                return "{\"sync\":true}";
            }

            Task<string> IClient.RequestAsync(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions)
            {
                AsyncCalled = true;
                return Task.FromResult("{\"async\":true}");
            }
        }

        private sealed class TestLocalService : AbstractService
        {
            public TestLocalService(Client client) : base(client)
            {
            }
        }

        [TestMethod]
        public void TerminalApiLocal_WithDefaultOrExplicitPlainHttpUrlConnectionClient_SelectsLocalTerminalTransport()
        {
            // 1. Lazy default HttpUrlConnectionClient
            var defaultClient = new Client(new Config
            {
                Endpoint = "https://192.0.2.1:8443/nexo",
                Environment = Environment.Test
            });
            var defaultLocal = new TerminalApiLocal(new TestLocalService(defaultClient));
            var defaultCloud = new ServiceResource(new TestLocalService(defaultClient), "https://checkout-test.adyen.com/v68/payments", null);
            Assert.IsTrue(ShouldUseLocalTerminalTransport(defaultLocal, defaultClient.HttpClient));
            Assert.IsFalse(ShouldUseLocalTerminalTransport(defaultCloud, defaultClient.HttpClient));

            // 2. Explicitly assigned plain HttpUrlConnectionClient BEFORE accessing lazy default
            var explicitBeforeClient = new Client(new Config
            {
                Endpoint = "https://192.0.2.1:8443/nexo",
                Environment = Environment.Test
            });
            explicitBeforeClient.HttpClient = new HttpUrlConnectionClient();
            var explicitBeforeLocal = new TerminalApiLocal(new TestLocalService(explicitBeforeClient));
            var explicitBeforeCloud = new ServiceResource(new TestLocalService(explicitBeforeClient), "https://checkout-test.adyen.com/v68/payments", null);
            Assert.IsTrue(ShouldUseLocalTerminalTransport(explicitBeforeLocal, explicitBeforeClient.HttpClient));
            Assert.IsFalse(ShouldUseLocalTerminalTransport(explicitBeforeCloud, explicitBeforeClient.HttpClient));

            // 3. Explicitly assigned plain HttpUrlConnectionClient AFTER accessing lazy default
            var explicitAfterClient = new Client(new Config
            {
                Endpoint = "https://192.0.2.1:8443/nexo",
                Environment = Environment.Test
            });
            var initialDefault = explicitAfterClient.HttpClient;
            Assert.IsInstanceOfType(initialDefault, typeof(HttpUrlConnectionClient));
            explicitAfterClient.HttpClient = new HttpUrlConnectionClient();
            Assert.AreNotSame(initialDefault, explicitAfterClient.HttpClient);
            var explicitAfterLocal = new TerminalApiLocal(new TestLocalService(explicitAfterClient));
            Assert.IsTrue(ShouldUseLocalTerminalTransport(explicitAfterLocal, explicitAfterClient.HttpClient));
        }

        [TestMethod]
        public void TerminalApiLocal_WithIndependentIClient_UsesCallerTransportSyncAndAsync()
        {
            var client = new Client(new Config
            {
                Endpoint = "https://192.0.2.1:8443/nexo",
                Environment = Environment.Test
            });
            var customClient = new IndependentCustomClient();
            client.HttpClient = customClient;

            var resource = new TerminalApiLocal(new TestLocalService(client));

            Assert.IsFalse(ShouldUseLocalTerminalTransport(resource, client.HttpClient));
            Assert.AreEqual("{\"sync\":true}", resource.Request("{}"));
            Assert.IsTrue(customClient.SyncCalled);
            Assert.AreEqual("{\"async\":true}", resource.RequestAsync("{}").GetAwaiter().GetResult());
            Assert.IsTrue(customClient.AsyncCalled);
        }

        private sealed class IndependentCustomClient : IClient
        {
            public bool SyncCalled { get; private set; }
            public bool AsyncCalled { get; private set; }

            public string Request(string endpoint, string json, Config config) => Request(endpoint, json, config, false, null);

            public string Request(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions)
            {
                SyncCalled = true;
                return "{\"sync\":true}";
            }

            public Task<string> RequestAsync(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions)
            {
                AsyncCalled = true;
                return Task.FromResult("{\"async\":true}");
            }

            public string Post(string endpoint, System.Collections.Generic.Dictionary<string, string> postParameters, Config config)
            {
                throw new NotSupportedException();
            }
        }

        private sealed class IssuedCertificate : IDisposable
        {
            public X509Certificate2 Root { get; private set; }
            public X509Certificate2 Leaf { get; private set; }
            public X509Chain Chain { get; private set; }

            public static IssuedCertificate Create(string rootCommonName, string leafCommonName)
            {
                var notBefore = DateTimeOffset.UtcNow.AddDays(-1);
                var notAfter = DateTimeOffset.UtcNow.AddDays(1);

                using (var rootKey = RSA.Create(2048))
                using (var leafKey = RSA.Create(2048))
                {
                    var rootRequest = new CertificateRequest($"CN={rootCommonName}, OU=Adyen CA, O=Adyen B.V.", rootKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    rootRequest.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
                    var root = rootRequest.CreateSelfSigned(notBefore.AddDays(-1), notAfter.AddDays(1));

                    var leafRequest = new CertificateRequest($"CN={leafCommonName}, O=Mock", leafKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    var leaf = leafRequest.Create(root, notBefore, notAfter, Guid.NewGuid().ToByteArray());

                    // The test root is not in the OS store, so build the chain from the extra store and allow the unknown root.
                    var chain = new X509Chain();
                    chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
                    chain.ChainPolicy.VerificationFlags = X509VerificationFlags.AllowUnknownCertificateAuthority;
                    chain.ChainPolicy.ExtraStore.Add(root);
                    chain.Build(leaf);

                    return new IssuedCertificate { Root = root, Leaf = leaf, Chain = chain };
                }
            }

            public void Dispose()
            {
                Chain.Dispose();
                Leaf.Dispose();
                Root.Dispose();
            }
        }

        private static bool ShouldUseLocalTerminalTransport(ServiceResource resource, IClient client)
        {
            var method = typeof(ServiceResource).GetMethod("ShouldUseLocalTerminalTransport", BindingFlags.Instance | BindingFlags.NonPublic);
            return (bool)method.Invoke(resource, new object[] { client });
        }

        private static HttpWebRequest GetLocalTerminalHttpWebRequest(HttpUrlConnectionClient client, string endpoint, Config config, bool isApiKeyRequired)
        {
            var method = typeof(HttpUrlConnectionClient).GetMethod("GetLocalTerminalHttpWebRequest", BindingFlags.Instance | BindingFlags.NonPublic);
            return (HttpWebRequest)method.Invoke(client, new object[] { endpoint, config, isApiKeyRequired, null });
        }

        private static bool InvokeValidationCallback(X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors, Environment environment)
        {
            var method = typeof(HttpUrlConnectionClient).GetMethod("ServerCertificateValidationCallback", BindingFlags.Static | BindingFlags.NonPublic);
            return (bool)method.Invoke(null, new object[] { null, certificate, chain, sslPolicyErrors, environment });
        }
    }
}

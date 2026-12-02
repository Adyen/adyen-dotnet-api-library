using System;
using System.Net.Http;
using System.Net.Security;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Adyen.HttpClient;
using Adyen.HttpClient.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using Environment = Adyen.Model.Environment;

namespace Adyen.Test
{
    [TestClass]
    public class HttpClientExtensionsTest
    {
        private const string LiveRoot = "Adyen Live Terminal Fleet Root";
        private const string TestRoot = "Adyen Test Terminal Fleet Root";

        [TestMethod]
        public void Given_Config_When_ConfigureHttpMessageHandler_Then_PlatformCertificateValidationIsUsed()
        {
            var handler = HttpClientExtensions.ConfigureHttpMessageHandler(new Config { Environment = Environment.Live });

            var clientHandler = handler as HttpClientHandler;
            Assert.IsNotNull(clientHandler);
            Assert.IsNull(clientHandler.ServerCertificateCustomValidationCallback);
        }

#if !NETSTANDARD2_0
        [TestMethod]
        [DataRow("P400-123456789.live.terminal.adyen.com")]
        [DataRow("P400-12345678AB.live.terminal.adyen.com")]
        [DataRow("legacy-terminal-certificate.live.terminal.adyen.com")]
        public void Given_TerminalCertificateIssuedByAdyenRoot_When_NameMismatch_Then_CertificateIsAccepted(string commonName)
        {
            using (var issued = IssuedCertificate.Create(LiveRoot, commonName))
            {
                bool result = HttpClientExtensions.ServerCertificateValidationCallback(null, issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch, Environment.Live);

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
                bool result = HttpClientExtensions.ServerCertificateValidationCallback(null, issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch, Environment.Live);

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
                bool result = HttpClientExtensions.ServerCertificateValidationCallback(null, issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch, environment);

                Assert.IsFalse(result);
            }
        }

        [TestMethod]
        public void Given_NoChain_When_NameMismatch_Then_CertificateIsRejected()
        {
            using (var issued = IssuedCertificate.Create(LiveRoot, "P400-123456789.live.terminal.adyen.com"))
            {
                bool result = HttpClientExtensions.ServerCertificateValidationCallback(null, issued.Leaf, null, SslPolicyErrors.RemoteCertificateNameMismatch, Environment.Live);

                Assert.IsFalse(result);
            }
        }

        [TestMethod]
        public void Given_TerminalCertificateIssuedByAdyenRoot_When_ChainErrors_Then_CertificateIsRejected()
        {
            using (var issued = IssuedCertificate.Create(LiveRoot, "P400-123456789.live.terminal.adyen.com"))
            {
                bool result = HttpClientExtensions.ServerCertificateValidationCallback(null, issued.Leaf, issued.Chain, SslPolicyErrors.RemoteCertificateNameMismatch | SslPolicyErrors.RemoteCertificateChainErrors, Environment.Live);

                Assert.IsFalse(result);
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
#endif

        [TestMethod]
        public void Given_DefaultHttpClient_When_LocalTerminalRequest_Then_SeparateHttpClientIsUsed()
        {
            var client = new Client(new Config { Environment = Environment.Live });

            var localClient = GetLocalTerminalHttpClient(client);

            Assert.IsNotNull(localClient);
            Assert.AreNotSame(client.HttpClient, localClient);
            Assert.AreSame(localClient, GetLocalTerminalHttpClient(client));
        }

        [TestMethod]
        public void Given_CustomHttpClient_When_LocalTerminalRequest_Then_CustomHttpClientIsUsed()
        {
            var client = new Client(new Config { Environment = Environment.Live }, new System.Net.Http.HttpClient());

            Assert.AreSame(client.HttpClient, GetLocalTerminalHttpClient(client));
        }

        [TestMethod]
        public void Given_ReplacedHttpClient_When_LocalTerminalRequest_Then_ReplacedHttpClientIsUsed()
        {
            var replacement = Substitute.For<IClient>();
            var client = new Client(new Config { Environment = Environment.Live }) { HttpClient = replacement };

            Assert.AreSame(replacement, GetLocalTerminalHttpClient(client));
        }

        [TestMethod]
        public void Given_TwoClientsWithTimeout_When_SecondClientGetsLocalTerminalHttpClientAfterStart_Then_DoesNotThrow()
        {
            var first = new Client(new Config { Environment = Environment.Live, Timeout = 5000 });
            var second = new Client(new Config { Environment = Environment.Live, Timeout = 10000 });

            var firstLocal = GetLocalTerminalHttpClient(first);
            Assert.IsNotNull(firstLocal);

            var staticClientField = typeof(Client).GetField("_localTerminalHttpClient", BindingFlags.Static | BindingFlags.NonPublic);
            var sharedHttpClient = (System.Net.Http.HttpClient)staticClientField.GetValue(null);
            using (var cts = new CancellationTokenSource())
            {
                cts.Cancel();
                try
                {
                    sharedHttpClient.GetAsync("https://127.0.0.1:1/", cts.Token).GetAwaiter().GetResult();
                }
                catch (OperationCanceledException)
                {
                }
            }

            Assert.ThrowsException<InvalidOperationException>(() => sharedHttpClient.Timeout = TimeSpan.FromSeconds(1));

            var secondLocal = GetLocalTerminalHttpClient(second);
            Assert.IsNotNull(secondLocal);
        }

        private static IClient GetLocalTerminalHttpClient(Client client)
        {
            var method = typeof(Client).GetMethod("GetLocalTerminalHttpClient", BindingFlags.Instance | BindingFlags.NonPublic);
            return (IClient)method.Invoke(client, null);
        }
    }
}

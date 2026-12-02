using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using Adyen.Security;

namespace Adyen.HttpClient
{
    public static class HttpClientExtensions
    {
        public static HttpMessageHandler ConfigureHttpMessageHandler(Config config)
        {
            return new HttpClientHandler
            {
                Proxy = config.Proxy,
                UseProxy = config.Proxy != null,
                UseDefaultCredentials = !config.HasApiKey && config.HasPassword
            };
        }

        /// <summary>
        /// Builds the default handler and adds <see cref="ServerCertificateValidationCallback"/>, for requests to a local terminal only.
        /// </summary>
        internal static HttpMessageHandler ConfigureLocalTerminalHttpMessageHandler(Config config)
        {
            var handler = (HttpClientHandler)ConfigureHttpMessageHandler(config);
            handler.ServerCertificateCustomValidationCallback =
                (message, certificate, chain, policyErrors) => ServerCertificateValidationCallback(message, certificate, chain, policyErrors, config.Environment);
            return handler;
        }

        private const string TestTerminalRootCommonName = "Adyen Test Terminal Fleet Root";
        private const string LiveTerminalRootCommonName = "Adyen Live Terminal Fleet Root";

        /// <summary>
        /// Accepts a certificate without errors, or one whose only error is a name mismatch, whose chain ends at Adyen's terminal root
        /// for the <paramref name="environment"/>, and whose CN is an Adyen terminal certificate name.
        /// Use this only on an <see cref="System.Net.Http.HttpClient"/> dedicated to a local terminal reached by IP address; never on a client that calls Adyen's cloud APIs.
        /// </summary>
        public static bool ServerCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors, Model.Environment environment)
        {
            switch (sslPolicyErrors)
            {
                case SslPolicyErrors.None:
                    return true;
                case SslPolicyErrors.RemoteCertificateNameMismatch:
                    return certificate != null
                           && IsAdyenTerminalRoot(chain, environment)
                           && TerminalCommonNameValidator.ValidateCertificate(certificate.Subject, environment);
                default:
                    return false;
            }
        }

        // Matched by name rather than fingerprint so a re-issued root keeps working; the chain is already trusted
        // by the OS store when the only policy error is a name mismatch.
        private static bool IsAdyenTerminalRoot(X509Chain chain, Model.Environment environment)
        {
            if (chain == null || chain.ChainElements.Count == 0)
            {
                return false;
            }

            var root = chain.ChainElements[chain.ChainElements.Count - 1].Certificate;
            if (root.Subject != root.Issuer)
            {
                return false;
            }

            string expectedCommonName = environment == Model.Environment.Live ? LiveTerminalRootCommonName : TestTerminalRootCommonName;
            return root.GetNameInfo(X509NameType.SimpleName, false) == expectedCommonName;
        }
    }
}
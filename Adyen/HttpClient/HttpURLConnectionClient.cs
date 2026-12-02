#region License
// /*
//  *                       ######
//  *                       ######
//  * ############    ####( ######  #####. ######  ############   ############
//  * #############  #####( ######  #####. ######  #############  #############
//  *        ######  #####( ######  #####. ######  #####  ######  #####  ######
//  * ###### ######  #####( ######  #####. ######  #####  #####   #####  ######
//  * ###### ######  #####( ######  #####. ######  #####          #####  ######
//  * #############  #############  #############  #############  #####  ######
//  *  ############   ############  #############   ############  #####  ######
//  *                                      ######
//  *                               #############
//  *                               ############
//  *
//  * Adyen Dotnet API Library
//  *
//  * Copyright (c) 2020 Adyen B.V.
//  * This file is open source and available under the MIT license.
//  * See the LICENSE file for more info.
//  */
#endregion

using Adyen.Constants;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Adyen.HttpClient.Interfaces;
using Adyen.Model;
using System.Security.Cryptography.X509Certificates;
using Adyen.Security;

namespace Adyen.HttpClient
{
    public class HttpUrlConnectionClient : IClient
    {
        private readonly Encoding _encoding = Encoding.UTF8;
        private const string TestTerminalRootCommonName = "Adyen Test Terminal Fleet Root";
        private const string LiveTerminalRootCommonName = "Adyen Live Terminal Fleet Root";

        public string Request(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions = null )
        {
            return RequestCore(endpoint, json, config, isApiKeyRequired, requestOptions, false);
        }

        internal string RequestLocalTerminal(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions = null)
        {
            return RequestCore(endpoint, json, config, isApiKeyRequired, requestOptions, true);
        }

        private string RequestCore(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions, bool localTerminal)
        {
            string responseText = null;
            var httpWebRequest = localTerminal
                ? GetLocalTerminalHttpWebRequest(endpoint, config, isApiKeyRequired, requestOptions)
                : GetHttpWebRequest(endpoint, config, isApiKeyRequired, requestOptions);
            if (config.HttpRequestTimeout > 0)
            {
                httpWebRequest.Timeout = config.HttpRequestTimeout;
            }
            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();
            }
            try
            {
                using (var response = (HttpWebResponse) httpWebRequest.GetResponse())
                {
                    using (var reader = new StreamReader(response.GetResponseStream(), _encoding))
                    {
                        responseText = reader.ReadToEnd();
                    }
                }
            }
            catch (WebException e)
            {
                HandleWebException(e);
            }
            return responseText;
        }

        /// <summary>
        /// HttpWebRequest asynchronous. 
        /// </summary>
        /// <param name="endpoint"></param>
        /// <param name="json"></param>
        /// <param name="config"></param>
        /// <param name="isApiKeyRequired"></param>
        /// <param name="requestOptions">Optional parameter used to specify the options for the request</param>
        /// <returns>Task<string></returns>
        public Task<string> RequestAsync(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions = null)
        {
            return RequestAsyncCore(endpoint, json, config, isApiKeyRequired, requestOptions, false);
        }

        internal Task<string> RequestLocalTerminalAsync(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions = null)
        {
            return RequestAsyncCore(endpoint, json, config, isApiKeyRequired, requestOptions, true);
        }

        private async Task<string> RequestAsyncCore(string endpoint, string json, Config config, bool isApiKeyRequired, RequestOptions requestOptions, bool localTerminal)
        {
            string responseText = null;
            //Set security protocol. Only TLS1.2
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var httpWebRequest = localTerminal
                ? GetLocalTerminalHttpWebRequest(endpoint, config, isApiKeyRequired, requestOptions)
                : GetHttpWebRequest(endpoint, config, isApiKeyRequired, requestOptions);
            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();
            }
            try
            {
                using (var response = (HttpWebResponse)await httpWebRequest.GetResponseAsync())
                {
                    using (var reader = new StreamReader(response.GetResponseStream(), _encoding))
                    {
                        responseText = await reader.ReadToEndAsync();
                    }
                }
            }
            catch (WebException e)
            {
                HandleWebException(e);
            }
            return responseText;
        }

        /// <summary>
        /// Handles the common http exceptions 
        /// </summary>
        /// <param name="e">WebException e</param>
        private static void HandleWebException(WebException e)
        {
            string responseText = null;
            //Add check on actual timeout before returning timeout
            if (e.Response == null && e.Status == WebExceptionStatus.Timeout)
            {
                throw new HttpClientException((int)HttpStatusCode.RequestTimeout, "HTTP Exception timeout", null, "No response", e);
            }
            //May occur for incorrect certificate: in such case the certificate validation failure is mapped to an UnknownError by Microsoft
            if (e.Response == null && e.Status == WebExceptionStatus.UnknownError)
            {
                throw new HttpClientException((int)HttpStatusCode.Ambiguous, "Potential certificate mismatch", null, e.Message, e);
            }
            if (e.Response == null)
            {
                throw new HttpClientException((int)e.Status, "Web Exception", null, "No response", e);
            }
            var response = (HttpWebResponse)e.Response;
            using (var sr = new StreamReader(response.GetResponseStream()))
            {
                responseText = sr.ReadToEnd();
            }
            throw new HttpClientException((int)response.StatusCode, "HTTP Exception", response.Headers, responseText, e);
        }

        [Obsolete("This is deprecated functionality by Adyen. Correct use request method with isApiKeyRequired parameter.")]
        public string Request(string endpoint, string json, Config config)
        {
            return this.Request(endpoint, json, config, false,null);
        }

        public string Post(string endpoint, Dictionary<string, string> postParameters, Config config)
        {
            var dictToString = QueryString(postParameters);
            byte[] postBytes = Encoding.UTF8.GetBytes(dictToString);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(endpoint);
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/x-www-form-urlencoded";
            httpWebRequest.ContentLength = postBytes.Length;
            if (config.Proxy != null)
            {
                httpWebRequest.Proxy = config.Proxy;
            }
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var stream = httpWebRequest.GetRequestStream())
            {
                stream.Write(postBytes, 0, postBytes.Length);
            }
            var response = (HttpWebResponse)httpWebRequest.GetResponse();
            return new StreamReader(response.GetResponseStream()).ReadToEnd();
        }

        public HttpWebRequest GetHttpWebRequest(string endpoint, Config config, bool isApiKeyRequired, RequestOptions requestOptions = null)
        {
            //Add default headers
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(endpoint);
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Headers.Add("Accept-Charset", "UTF-8");
            httpWebRequest.Headers.Add("Cache-Control", "no-cache");
            httpWebRequest.UserAgent = $"{config.ApplicationName} {ClientConfig.UserAgentSuffix}{ClientConfig.LibVersion}";
            if (!string.IsNullOrWhiteSpace(requestOptions?.IdempotencyKey))
            {
                httpWebRequest.Headers.Add("Idempotency-Key", requestOptions?.IdempotencyKey);
            }
            //Use one of two authentication method.
            if (isApiKeyRequired || !string.IsNullOrEmpty(config.XApiKey))
            {
                httpWebRequest.Headers.Add("x-api-key", config.XApiKey);
            }
            else if (!string.IsNullOrEmpty(config.Password))
            {
                var authString = config.Username + ":" + config.Password;
                var bytes = Encoding.UTF8.GetBytes(authString);
                var credentials = Convert.ToBase64String(bytes);
                httpWebRequest.Headers.Add("Authorization", "Basic " + credentials);
                httpWebRequest.UseDefaultCredentials = true;
            }
            if (config.Proxy != null)
            {
                httpWebRequest.Proxy = config.Proxy;
            }
            return httpWebRequest;
        }

        internal HttpWebRequest GetLocalTerminalHttpWebRequest(string endpoint, Config config, bool isApiKeyRequired, RequestOptions requestOptions = null)
        {
            var httpWebRequest = GetHttpWebRequest(endpoint, config, isApiKeyRequired, requestOptions);
            var environment = config.Environment;
            httpWebRequest.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) =>
                ServerCertificateValidationCallback(sender, certificate, chain, sslPolicyErrors, environment);
            return httpWebRequest;
        }

        internal static bool ServerCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors, Model.Enum.Environment environment)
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
        private static bool IsAdyenTerminalRoot(X509Chain chain, Model.Enum.Environment environment)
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

            string expectedCommonName = environment == Model.Enum.Environment.Live ? LiveTerminalRootCommonName : TestTerminalRootCommonName;
            return root.GetNameInfo(X509NameType.SimpleName, false) == expectedCommonName;
        }

        public static string QueryString(IDictionary<string, string> dict)
        {
            var list = new List<string>();
            foreach (var item in dict)
            {
                list.Add(item.Key + "=" + HttpUtility.UrlEncode(item.Value));
            }
            return string.Join("&", list);
        }
    }
}

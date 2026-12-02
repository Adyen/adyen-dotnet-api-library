using System;
using System.Net.Http;
using Adyen.Constants;
using Adyen.Exceptions;
using Adyen.HttpClient;
using Adyen.HttpClient.Interfaces;
using Adyen.Service.Resource.Terminal;
using Environment = Adyen.Model.Environment;

namespace Adyen
{
    public class Client
    {
        public Config Config { get; set; }

        public string ApplicationName { get; set; }

        public delegate void CallbackLogHandler(string message);

        public event CallbackLogHandler LogCallback;
        private static System.Net.Http.HttpClient _httpClient;
        private static System.Net.Http.HttpClient _localTerminalHttpClient;
        private IClient _defaultHttpClient;
        private IClient _localTerminalClient;

        [Obsolete("Providing username and password are obsolete, please use Config instead.")]
        public Client(string username, string password, Environment environment, string liveEndpointUrlPrefix = null)
        {
            Config = new Config
            {
                Username = username,
                Password = password,
                Environment = environment
            };
            SetEnvironment(environment, liveEndpointUrlPrefix);
            
            HttpClient = _defaultHttpClient = new HttpClientWrapper(Config, GetHttpClient());
        }
        
        [Obsolete("Providing x-api-key is obsolete, please use Config instead.")]
        public Client(string xapikey, Environment environment, string liveEndpointUrlPrefix = null)
        {
            Config = new Config
            {
                XApiKey = xapikey,
                Environment = environment,
                LiveEndpointUrlPrefix = liveEndpointUrlPrefix
            };
            SetEnvironment(environment, Config.LiveEndpointUrlPrefix);

            HttpClient = _defaultHttpClient = new HttpClientWrapper(Config, GetHttpClient());
        }

        public Client(Config config)
        {
            Config = config;
            SetEnvironment(Config.Environment, Config.LiveEndpointUrlPrefix);
            HttpClient = _defaultHttpClient = new HttpClientWrapper(Config, GetHttpClient());
        }

        public Client(Config config, System.Net.Http.HttpClient httpClient)
        {
            Config = config;
            SetEnvironment(Config.Environment, Config.LiveEndpointUrlPrefix);
            HttpClient = new HttpClientWrapper(Config, httpClient);
        }

        public Client(Config config, IHttpClientFactory factory, string clientName = null)
        {
            Config = config;
            SetEnvironment(config.Environment, Config.LiveEndpointUrlPrefix);
            HttpClient = clientName != null ? new HttpClientWrapper(Config, factory.CreateClient(clientName)) : new HttpClientWrapper(Config, factory.CreateClient());
        }

        public void SetEnvironment(Environment environment, string liveEndpointUrlPrefix = "")
        {
            Config.Environment = environment;
            Config.LiveEndpointUrlPrefix = liveEndpointUrlPrefix;
        }

        public string GetCloudApiEndpoint() {
            // Check if the cloud api endpoint has not already been set
            if (Config.CloudApiEndPoint != null)
            {
                return Config.CloudApiEndPoint;
            }
            // If not switch through environment and return default EU
            if (Config.Environment == Environment.Live)
            {
                switch (Config.TerminalApiRegion)
                {
                    case Region.AU:
                        return ClientConfig.CloudApiEndPointAULive;
                    case Region.US:
                        return ClientConfig.CloudApiEndPointUSLive;
                    case Region.APSE:
                        return ClientConfig.CloudApiEndPointAPSELive;
                    case Region.EU:
                    default:
                        return ClientConfig.CloudApiEndPointEULive;
                }
            }
            return ClientConfig.CloudApiEndPointTest;
        }
        
        // Get a new HttpClient and set a timeout
        private System.Net.Http.HttpClient GetHttpClient()
        {
            if (_httpClient == null)
                _httpClient = new System.Net.Http.HttpClient(HttpClientExtensions.ConfigureHttpMessageHandler(Config));
            // Set Timeout for HttpClient
            if (Config.Timeout != default)
            {
                _httpClient.Timeout = TimeSpan.FromMilliseconds(Config.Timeout);
            }
            return _httpClient;
        }

        /// <summary>
        /// Returns the <see cref="IClient"/> for requests to <see cref="Config.LocalTerminalApiEndpoint"/>. A local terminal is reached by IP address,
        /// so when this client uses the library's default HttpClient, local requests go through a separate HttpClient that validates the terminal
        /// certificate; the default HttpClient keeps platform validation for Adyen's cloud hosts.
        /// </summary>
        internal IClient GetLocalTerminalHttpClient()
        {
            if (_defaultHttpClient == null || !ReferenceEquals(HttpClient, _defaultHttpClient))
            {
                return HttpClient;
            }
            if (_localTerminalClient == null)
            {
                if (_localTerminalHttpClient == null)
                {
                    var localTerminalHttpClient = new System.Net.Http.HttpClient(HttpClientExtensions.ConfigureLocalTerminalHttpMessageHandler(Config));
                    if (Config.Timeout != default)
                    {
                        localTerminalHttpClient.Timeout = TimeSpan.FromMilliseconds(Config.Timeout);
                    }
                    _localTerminalHttpClient = localTerminalHttpClient;
                }
                _localTerminalClient = new HttpClientWrapper(Config, _localTerminalHttpClient);
            }
            return _localTerminalClient;
        }

        public IClient HttpClient { get; set; }

        public string LibraryVersion => ClientConfig.LibVersion;

        public void LogLine(string message)
        {
            if (LogCallback != null)
            {
                LogCallback(message);
            }
        }
    }
}

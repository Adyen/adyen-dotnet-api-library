#region Licence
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
//  * Copyright (c) 2019 Adyen B.V.
//  * This file is open source and available under the MIT license.
//  * See the LICENSE file for more info.
//  */
#endregion

using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Threading.Tasks;
using Adyen.HttpClient;
using Adyen.HttpClient.Interfaces;
using Adyen.Model;

namespace Adyen.Service
{
    public class ServiceResource
    {
        private readonly AbstractService _abstractService;
        private readonly bool _localTerminal;
        protected string Endpoint;
       
        public ServiceResource(AbstractService abstractService, string endpoint, List<string> requiredFields)
        {
            _abstractService = abstractService;
            Endpoint = endpoint;
        }

        private protected ServiceResource(AbstractService abstractService, string endpoint, List<string> requiredFields, bool localTerminal)
            : this(abstractService, endpoint, requiredFields)
        {
            _localTerminal = localTerminal;
        }

        internal bool ShouldUseLocalTerminalTransport(IClient clientInterface)
        {
            return _localTerminal && clientInterface != null && clientInterface.GetType() == typeof(HttpUrlConnectionClient);
        }

        public string Request(string json, RequestOptions requestOptions = null)
        {
            var clientInterface = _abstractService.Client.HttpClient;
            var config = _abstractService.Client.Config;
            if (ShouldUseLocalTerminalTransport(clientInterface))
            {
                return ((HttpUrlConnectionClient)clientInterface).RequestLocalTerminal(Endpoint, json, config, _abstractService.IsApiKeyRequired, requestOptions);
            }
            return clientInterface.Request(Endpoint, json, config, _abstractService.IsApiKeyRequired, requestOptions);
        }

        public Task<string> RequestAsync(string json, RequestOptions requestOptions = null)
        {
            var clientInterface = _abstractService.Client.HttpClient;
            var config = _abstractService.Client.Config;
            if (ShouldUseLocalTerminalTransport(clientInterface))
            {
                return ((HttpUrlConnectionClient)clientInterface).RequestLocalTerminalAsync(Endpoint, json, config, false, requestOptions);
            }
            return clientInterface.RequestAsync(Endpoint, json, config,false, requestOptions);
        }
    }
}
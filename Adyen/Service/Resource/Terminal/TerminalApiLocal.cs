using System;

namespace Adyen.Service.Resource.Terminal
{
    [Obsolete("Use TerminalApiLocalClient instead.")]
    public class TerminalApiLocal: ServiceResource
    {
        [Obsolete("Use TerminalApiLocalClient instead.")]
        public TerminalApiLocal(AbstractService abstractService) 
            : base(abstractService, abstractService.Client.Config.LocalTerminalApiEndpoint, localTerminal: true)
        {
        }
    }
}
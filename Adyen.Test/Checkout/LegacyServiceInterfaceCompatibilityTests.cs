using System.Net;
using System.Text;
using Adyen.Core.Options;
using Adyen.Checkout.Extensions;
using Adyen.Checkout.Services;
using Adyen.Checkout.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Checkout
{
    [TestClass]
    public class LegacyServiceInterfaceCompatibilityTests
    {
        [TestMethod]
        public void Given_AddPaymentsService_When_ResolvingLegacyInterface_Then_UsesConfiguredClient()
        {
            var baseAddress = new Uri("https://checkout.example.com/");
            using var host = Host.CreateDefaultBuilder()
                .ConfigureCheckout((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options => options.Environment = AdyenEnvironment.Test);
                    services.AddPaymentsService(httpClientOptions: client => client.BaseAddress = baseAddress);
                })
                .Build();

            var legacy = host.Services.GetRequiredService<IPaymentsService>();
            Assert.IsInstanceOfType<PaymentsService>(legacy);
            Assert.AreEqual(baseAddress, legacy.HttpClient.BaseAddress);
        }
    }
}

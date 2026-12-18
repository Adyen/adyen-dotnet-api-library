using System.Net;
using Adyen.Core;
using Adyen.Core.Options;
using Adyen.LegalEntityManagement.Extensions;
using Adyen.LegalEntityManagement.Models;
using Adyen.LegalEntityManagement.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.LegalEntityManagement.HostedOnboarding
{
    [TestClass]
    public class HostedOnboardingTest
    {
        private readonly HttpResponseMessage _response = new(HttpStatusCode.OK);
        private readonly HostedOnboardingService _hostedOnboardingService;

        public HostedOnboardingTest()
        {
            IHost testHost = Host.CreateDefaultBuilder()
                .ConfigureLegalEntityManagement((context, services, config) =>
                {
                    config.ConfigureAdyenOptions(options =>
                    {
                        options.Environment = AdyenEnvironment.Test;
                    });
                    services.AddHostedOnboardingService(httpClientBuilderOptions: builder =>
                        builder.ConfigurePrimaryHttpMessageHandler(() => new MockDelegatingHandler(_ => _response)));
                })
                .Build();
            _hostedOnboardingService = testHost.Services.GetRequiredService<HostedOnboardingService>();
        }

        [TestMethod]
        public async Task GetLinkToAdyenHostedOnboardingPageAsyncTest()
        {
            // Arrange
            var json = "{\"url\":\"https://test.adyen.com/checkout/123\",\"expiresAt\":\"2025-12-31T23:59:59Z\"}";
            var legalEntityId = "LE12345";
            var onboardingLinkInfo = new OnboardingLinkInfo();

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await  _hostedOnboardingService.GetLinkToAdyenhostedOnboardingPageAsync(legalEntityId, new Option<OnboardingLinkInfo>(onboardingLinkInfo), null, CancellationToken.None);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var onboardingLink = response.Ok();
            Assert.IsNotNull(onboardingLink);
            Assert.AreEqual("https://test.adyen.com/checkout/123", onboardingLink.Url);
        }

        [TestMethod]
        public async Task GetOnboardingLinkThemeAsyncTest()
        {
            // Arrange
            var json = "{\"createdAt\":\"2022-10-31T01:30:00+01:00\",\"description\":\"string\",\"id\":\"SE322KT223222D5FJ7TJN2986\",\"properties\":{\"sample\":\"string\"},\"updatedAt\":\"2022-10-31T01:30:00+01:00\"}";
            var themeId = "SE322KT223222D5FJ7TJN2986";

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response = await  _hostedOnboardingService.GetOnboardingLinkThemeAsync(themeId);

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var onboardingTheme = response.Ok();
            Assert.IsNotNull(onboardingTheme);
            Assert.AreEqual(themeId, onboardingTheme.Id);
        }

        [TestMethod]
        public async Task ListHostedOnboardingPageThemesAsyncTest()
        {
            // Arrange
            var json = TestUtilities.GetTestFileContent("mocks/legalentitymanagement/OnboardingThemes.json");

            _response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // Act
            var response =  await  _hostedOnboardingService.ListHostedOnboardingPageThemesAsync();

            // Assert
            Assert.IsNotNull(response);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var onboardingThemes = response.Ok();
            Assert.IsNotNull(onboardingThemes);
            Assert.AreEqual(1, onboardingThemes.Themes.Count);
            Assert.AreEqual("SE322KT223222D5FJ7TJN2986", onboardingThemes.Themes[0].Id);
        }
    }
}
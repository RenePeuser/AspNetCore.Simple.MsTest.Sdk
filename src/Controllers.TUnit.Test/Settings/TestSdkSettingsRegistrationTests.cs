using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Controllers.TUnit.Test.Settings
{
    /// <summary>
    /// <c>AddAssertableHttpClient(configuration, settings => ...)</c> is the only registration call, and it
    /// is commonly made twice: by the consumer from <c>registerServices</c> and by <c>ApiTestBase&lt;T&gt;</c>
    /// right after. The second call used to drop the consumer's delegate silently, because the first
    /// configured registration won: the global DifferenceFunc never ran and every createdAt suddenly
    /// showed up as a snapshot mismatch.
    /// </summary>
    [Category("TUnit Settings")]
    [NotInParallel("TestSdkSettingsRegistrationTests")]
    public sealed class TestSdkSettingsRegistrationTests
    {
        [Test]
        public void AddAssertableHttpClientCalledTwiceMustApplyBothSettings()
        {
            var configuration = new ConfigurationBuilder().Build();
            var services = new ServiceCollection();

            // The consumer from registerServices, then ApiTestBase<T> itself.
            services.AddAssertableHttpClient(configuration, settings => settings.WriteResponse = false);
            services.AddAssertableHttpClient(configuration, settings => settings.ResponseFolderName = "Snapshots");

            using var provider = services.BuildServiceProvider();
            var settings = provider.GetRequiredService<TestSdkSettings>();

            Assert.Expect.AreEqual("Snapshots",
                                 settings.ResponseFolderName,
                                 because: "The second configureSettings must reach the one settings instance as well.",
                                 fix: "AddTestSdkSettings(configuration, configureSettings) must apply configureSettings to an already configured instance instead of returning early.");

            Assert.Expect.IsFalse(settings.WriteResponse,
                                because: "The first configureSettings must survive the second registration.",
                                fix: "AddTestSdkSettings(configuration, configureSettings) must never replace an already configured instance.");
        }

        [Test]
        public void EveryConfigureSettingsMustBeAppliedInCallOrder()
        {
            var configuration = new ConfigurationBuilder().Build();
            var services = new ServiceCollection();

            services.AddAssertableHttpClient(configuration, settings => settings.ResponseFolderName = "First");
            services.AddAssertableHttpClient(configuration, settings => settings.RequestFolderName = "Second");
            services.AddAssertableHttpClient(configuration, settings => settings.ResponseFolderName = "Third");

            using var provider = services.BuildServiceProvider();
            var settings = provider.GetRequiredService<TestSdkSettings>();

            Assert.Expect.AreEqual("Third",
                                 settings.ResponseFolderName,
                                 because: "A later configureSettings overrides an earlier one for the same property.",
                                 fix: "Apply every configureSettings to the one instance, in call order.");

            Assert.Expect.AreEqual("Second",
                                 settings.RequestFolderName,
                                 because: "A configureSettings touching another property must not be lost.",
                                 fix: "Apply every configureSettings to the one instance, in call order.");
        }
    }
}
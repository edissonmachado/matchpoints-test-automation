using Microsoft.Playwright;
using UiTests.Framework.Configuration;
using Xunit;

namespace UiTests.Framework.Fixtures;

/// <summary>
/// xUnit class fixture that owns the Playwright instance and browser.
/// One browser is shared across all tests in a test class, which is
/// significantly faster than launching a new browser per test.
///
/// A fresh <see cref="IBrowserContext"/> (and page) is created per test
/// inside <see cref="TestBase"/>, which gives full isolation without
/// the cost of browser startup.
///
/// Usage: inherit from <see cref="TestBase"/>, which already wires this up.
/// </summary>
public sealed class PlaywrightFixture : IAsyncLifetime
{
    public IPlaywright Playwright { get; private set; } = null!;
    public IBrowser Browser { get; private set; } = null!;
    public TestSettings Settings { get; } = ConfigurationLoader.Load();

    public async Task InitializeAsync()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        var launchOptions = new BrowserTypeLaunchOptions
        {
            Headless = Settings.Browser.Headless,
            SlowMo   = Settings.Browser.SlowMo,
        };

        Browser = Settings.Browser.BrowserType.ToLowerInvariant() switch
        {
            "firefox" => await Playwright.Firefox.LaunchAsync(launchOptions),
            "webkit"  => await Playwright.Webkit.LaunchAsync(launchOptions),
            _         => await Playwright.Chromium.LaunchAsync(launchOptions),
        };
    }

    public async Task DisposeAsync()
    {
        await Browser.DisposeAsync();
        Playwright.Dispose();
    }
}

using Microsoft.Playwright;
using UiTests.Framework.Configuration;
using UiTests.Framework.Utils;
using Xunit;
using Xunit.Abstractions;

namespace UiTests.Framework.Fixtures;

/// <summary>
/// Base class for all UI tests.
///
/// Lifecycle per test:
///   InitializeAsync  → creates a fresh browser context + page, starts tracing
///   [test runs]
///   DisposeAsync     → captures screenshot, saves trace, disposes context
///
/// Derive from this class and pass <see cref="PlaywrightFixture"/> from xUnit:
/// <code>
///   public class MyTests : TestBase
///   {
///       public MyTests(PlaywrightFixture fixture, ITestOutputHelper output)
///           : base(fixture, output) { }
///   }
/// </code>
/// </summary>
public abstract class TestBase : IClassFixture<PlaywrightFixture>, IAsyncLifetime
{
    protected readonly PlaywrightFixture Fixture;
    protected readonly TestSettings Settings;
    protected readonly ITestOutputHelper Output;

    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;

    protected TestBase(PlaywrightFixture fixture, ITestOutputHelper output)
    {
        Fixture = fixture;
        Settings = fixture.Settings;
        Output = output;
    }

    public virtual async Task InitializeAsync()
    {
        Context = await Fixture.Browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL      = Settings.BaseUrl,
            ViewportSize = new ViewportSize { Width = 1280, Height = 800 },
        });

        Context.SetDefaultTimeout(Settings.Browser.Timeout);

        // Start Playwright tracing (captured on every test for post-mortem analysis)
        if (!string.IsNullOrEmpty(Settings.Browser.TracesPath))
        {
            await Context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots   = true,
                Sources     = true,
            });
        }

        Page = await Context.NewPageAsync();

        // Forward browser console messages to xUnit output for easier debugging
        Page.Console += (_, msg) => Output.WriteLine($"[browser:{msg.Type}] {msg.Text}");
    }

    public virtual async Task DisposeAsync()
    {
        // --- Screenshot ---
        if (!string.IsNullOrEmpty(Settings.Browser.ScreenshotsPath))
        {
            await ScreenshotHelper.CaptureAsync(Page, Settings.Browser.ScreenshotsPath, Output);
        }

        // --- Trace ---
        if (!string.IsNullOrEmpty(Settings.Browser.TracesPath))
        {
            Directory.CreateDirectory(Settings.Browser.TracesPath);
            var tracePath = Path.Combine(
                Settings.Browser.TracesPath,
                $"trace_{DateTime.Now:yyyyMMdd_HHmmss_fff}.zip");

            await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
            Output.WriteLine($"Trace saved: {tracePath}");
        }

        await Context.DisposeAsync();
    }

    /// <summary>
    /// Constructs a path relative to the tenant root.
    /// E.g. TenantPath("login") → "/matchpoints-demo/login"
    /// Playwright will combine this with the configured BaseUrl.
    /// </summary>
    protected string TenantPath(string relativePath) =>
        $"/{Settings.TenantSlug}/{relativePath.TrimStart('/')}";
}

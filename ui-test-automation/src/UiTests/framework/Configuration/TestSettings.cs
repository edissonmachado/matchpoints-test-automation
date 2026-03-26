namespace UiTests.Framework.Configuration;

/// <summary>Root configuration model bound from appsettings.json.</summary>
public class TestSettings
{
    /// <summary>Base URL of the application, e.g. "http://localhost".</summary>
    public string BaseUrl { get; set; } = "http://localhost";

    /// <summary>Tenant slug used to build tenant-scoped URLs, e.g. "matchpoints-demo".</summary>
    public string TenantSlug { get; set; } = "matchpoints-demo";

    public BrowserSettings Browser { get; set; } = new();

    public CredentialsSettings Credentials { get; set; } = new();
}

public class BrowserSettings
{
    /// <summary>Browser to use: "chromium" (default), "firefox", or "webkit".</summary>
    public string BrowserType { get; set; } = "chromium";

    /// <summary>Run browser in headless mode. Override via TEST_ENV=dev for headed.</summary>
    public bool Headless { get; set; } = true;

    /// <summary>Milliseconds to wait between Playwright actions (useful for debugging).</summary>
    public float SlowMo { get; set; } = 0;

    /// <summary>Default timeout in milliseconds for all Playwright operations.</summary>
    public int Timeout { get; set; } = 30_000;

    /// <summary>Directory for captured screenshots. Null disables screenshots.</summary>
    public string? ScreenshotsPath { get; set; } = "screenshots";

    /// <summary>Directory for Playwright trace files. Null disables tracing.</summary>
    public string? TracesPath { get; set; } = "traces";
}

public class CredentialsSettings
{
    public string AdminEmail { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
    public string PlayerEmail { get; set; } = string.Empty;
    public string PlayerPassword { get; set; } = string.Empty;
}

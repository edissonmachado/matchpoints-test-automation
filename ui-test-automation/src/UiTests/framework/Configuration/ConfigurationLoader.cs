using Microsoft.Extensions.Configuration;

namespace UiTests.Framework.Configuration;

/// <summary>
/// Loads <see cref="TestSettings"/> from layered JSON config files and environment variables.
///
/// Resolution order (later sources override earlier ones):
///   1. config/appsettings.json          — shared defaults
///   2. config/appsettings.{env}.json    — per-environment overrides
///   3. Environment variables prefixed with UITESTS_
///
/// The active environment is controlled by the TEST_ENV variable (default: "dev").
/// Example: TEST_ENV=staging dotnet test
/// </summary>
public static class ConfigurationLoader
{
    private static TestSettings? _cached;
    private static readonly object _lock = new();

    public static TestSettings Load()
    {
        if (_cached is not null)
            return _cached;

        lock (_lock)
        {
            if (_cached is not null)
                return _cached;

            var environment = Environment.GetEnvironmentVariable("TEST_ENV") ?? "dev";
            var configDir = ResolveConfigDirectory();

            var config = new ConfigurationBuilder()
                .SetBasePath(configDir)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables("UITESTS_")
                .Build();

            _cached = config.Get<TestSettings>() ?? new TestSettings();
        }

        return _cached;
    }

    /// <summary>
    /// Looks for a "config" folder adjacent to the test assembly output.
    /// Falls back to the output directory itself (for CI environments where config
    /// files are copied flat).
    /// </summary>
    private static string ResolveConfigDirectory()
    {
        var outputDir = AppContext.BaseDirectory;
        var configPath = Path.Combine(outputDir, "config");
        return Directory.Exists(configPath) ? configPath : outputDir;
    }
}

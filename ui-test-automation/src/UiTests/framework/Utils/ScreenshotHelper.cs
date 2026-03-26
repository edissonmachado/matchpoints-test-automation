using Microsoft.Playwright;
using Xunit.Abstractions;

namespace UiTests.Framework.Utils;

/// <summary>
/// Captures Playwright screenshots and saves them to disk.
///
/// Screenshots are taken at the end of every test. File names include a timestamp
/// so they can be correlated with test output logs.
///
/// To view screenshots, check the configured <c>Browser.ScreenshotsPath</c>
/// directory (default: "screenshots/" relative to the test output folder).
/// </summary>
public static class ScreenshotHelper
{
    /// <summary>
    /// Captures a full-page screenshot and writes it to <paramref name="directory"/>.
    /// Logs the path to <paramref name="output"/> when provided.
    /// Silently skips if the page is already closed.
    /// </summary>
    public static async Task CaptureAsync(
        IPage? page,
        string? directory,
        ITestOutputHelper? output = null)
    {
        if (page is null || string.IsNullOrEmpty(directory))
            return;

        try
        {
            Directory.CreateDirectory(directory);

            var fileName = $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            var filePath = Path.Combine(directory, fileName);

            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path     = filePath,
                FullPage = true,
            });

            output?.WriteLine($"Screenshot saved: {filePath}");
        }
        catch (Exception ex)
        {
            // Don't let screenshot failures mask the real test failure
            output?.WriteLine($"Screenshot capture failed: {ex.Message}");
        }
    }
}

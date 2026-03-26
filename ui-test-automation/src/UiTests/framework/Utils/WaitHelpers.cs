using Microsoft.Playwright;

namespace UiTests.Framework.Utils;

/// <summary>
/// Utility methods for common waiting patterns in Playwright tests.
/// Prefer these over bare <c>await Task.Delay()</c> calls — explicit waits
/// are faster and more reliable.
/// </summary>
public static class WaitHelpers
{
    /// <summary>
    /// Waits for all in-flight network requests to finish.
    /// Useful after form submissions before asserting on redirected pages.
    /// </summary>
    public static async Task WaitForNetworkIdleAsync(IPage page, int timeoutMs = 10_000)
    {
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle,
            new PageWaitForLoadStateOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Waits until the URL contains <paramref name="fragment"/>.
    /// Helpful for asserting navigation after login/logout.
    /// </summary>
    public static async Task WaitForUrlFragmentAsync(IPage page, string fragment, int timeoutMs = 10_000)
    {
        await page.WaitForURLAsync(
            url => url.Contains(fragment, StringComparison.OrdinalIgnoreCase),
            new PageWaitForURLOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Waits until the URL no longer contains <paramref name="fragment"/>.
    /// Useful for asserting a redirect away from pages like /login.
    /// </summary>
    public static async Task WaitForUrlNotContainingFragmentAsync(IPage page, string fragment, int timeoutMs = 10_000)
    {
        await page.WaitForURLAsync(
            url => !url.Contains(fragment, StringComparison.OrdinalIgnoreCase),
            new PageWaitForURLOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Polls the given condition until it returns true or times out.
    /// Falls back to a simple loop with exponential back-off.
    /// </summary>
    public static async Task WaitUntilAsync(
        Func<Task<bool>> condition,
        int timeoutMs = 10_000,
        int pollingIntervalMs = 200)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);

        while (DateTime.UtcNow < deadline)
        {
            if (await condition())
                return;

            await Task.Delay(pollingIntervalMs);
        }

        throw new TimeoutException(
            $"Condition not met within {timeoutMs} ms.");
    }

    /// <summary>
    /// Waits for an element matching <paramref name="selector"/> to be visible.
    /// </summary>
    public static async Task WaitForSelectorAsync(IPage page, string selector, int timeoutMs = 10_000)
    {
        await page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = timeoutMs,
        });
    }
}

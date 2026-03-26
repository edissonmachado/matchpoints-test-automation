using Microsoft.Playwright;

namespace UiTests.Framework.Components;

/// <summary>
/// Reusable component that wraps the application's error message element.
///
/// The app renders errors inside a &lt;div class="error"&gt; element.
/// This component provides helpers to check visibility and read the message text.
/// </summary>
public class ErrorMessage
{
    private readonly IPage _page;

    // Matches the .error CSS class used throughout the app for error display
    private ILocator Container => _page.Locator(".error");

    public ErrorMessage(IPage page)
    {
        _page = page;
    }

    /// <summary>Returns true if an error message is currently displayed.</summary>
    public async Task<bool> IsVisibleAsync() =>
        await Container.IsVisibleAsync();

    /// <summary>Returns the text content of the error message.</summary>
    public async Task<string> GetTextAsync() =>
        (await Container.InnerTextAsync()).Trim();

    /// <summary>
    /// Waits up to <paramref name="timeoutMs"/> milliseconds for the error to appear.
    /// Use this after an action that is expected to produce an error.
    /// </summary>
    public async Task WaitForAsync(int timeoutMs = 5_000) =>
        await Container.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = timeoutMs,
        });
}

using Microsoft.Playwright;

namespace UiTests.Framework.Pages;

/// <summary>
/// Base class for all Page Object Models.
/// Holds the Playwright page reference and provides shared navigation helpers.
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    /// <summary>Navigates to the given URL and waits for the network to be idle.</summary>
    public async Task NavigateAsync(string url)
    {
        await Page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
        });
    }

    /// <summary>Returns the current page URL.</summary>
    public string CurrentUrl => Page.Url;

    /// <summary>Returns the document title.</summary>
    public async Task<string> GetTitleAsync() => await Page.TitleAsync();

    /// <summary>Waits for the page URL to contain the given substring.</summary>
    public async Task WaitForUrlContainsAsync(string substring, int timeoutMs = 10_000)
    {
        await Page.WaitForURLAsync(
            url => url.Contains(substring, StringComparison.OrdinalIgnoreCase),
            new PageWaitForURLOptions { Timeout = timeoutMs });
    }
}

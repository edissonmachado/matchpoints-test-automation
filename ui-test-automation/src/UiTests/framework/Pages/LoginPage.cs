using Microsoft.Playwright;
using UiTests.Framework.Components;

namespace UiTests.Framework.Pages;

/// <summary>
/// Page Object Model for the MatchPoints login page.
///
/// URL pattern: /{tenantSlug}/login
///
/// Corresponding component: Web/src/pages/LoginPage.tsx
/// The form has:
///   - #email      — email input
///   - #password   — password input
///   - button[type=submit]  — "Login" submit button
///   - .error      — error message container (visible on failed login)
///   - a[href*=register]  — "Register" link
/// </summary>
public class LoginPage : BasePage
{
    // --- Locators ---
    private ILocator EmailInput      => Page.Locator("#email");
    private ILocator PasswordInput   => Page.Locator("#password");
    private ILocator SubmitButton    => Page.Locator("button[type='submit']");
    private ILocator RegisterLink    => Page.Locator("form a[href$='/register']");
    private ILocator TenantNameLabel => Page.Locator("h1 ~ p, p").First; // tenant name shown above heading

    public ErrorMessage ErrorMessage { get; }

    public LoginPage(IPage page) : base(page)
    {
        ErrorMessage = new ErrorMessage(page);
    }

    // --- Navigation ---

    /// <summary>Navigates directly to /{tenantSlug}/login.</summary>
    public async Task GoToAsync(string tenantSlug) =>
        await NavigateAsync($"/{tenantSlug}/login");

    // --- Actions ---

    /// <summary>Types into the email field.</summary>
    public async Task FillEmailAsync(string email)
    {
        await EmailInput.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await EmailInput.FillAsync(email);
    }

    /// <summary>Types into the password field.</summary>
    public async Task FillPasswordAsync(string password) =>
        await PasswordInput.FillAsync(password);

    /// <summary>Clicks the submit button and waits for navigation or error response.</summary>
    public async Task ClickSubmitAsync() =>
        await SubmitButton.ClickAsync();

    /// <summary>
    /// Fills credentials and submits the login form.
    /// Does NOT assert outcome — caller decides what to verify.
    /// </summary>
    public async Task LoginAsync(string email, string password)
    {
        await FillEmailAsync(email);
        await FillPasswordAsync(password);
        await ClickSubmitAsync();
    }

    // --- Assertions / Queries ---

    /// <summary>Returns true when the login heading is visible — used to confirm the page loaded.</summary>
    public async Task<bool> IsLoadedAsync() =>
        await Page.Locator("h1").Filter(new LocatorFilterOptions { HasText = "Login" }).IsVisibleAsync();

    /// <summary>Returns true when the submit button is in loading state ("Logging in...").</summary>
    public async Task<bool> IsSubmittingAsync() =>
        await SubmitButton.InnerTextAsync() == "Logging in...";

    /// <summary>Returns true when the submit button is enabled (i.e. not disabled).</summary>
    public async Task<bool> IsSubmitEnabledAsync() =>
        await SubmitButton.IsEnabledAsync();

    /// <summary>Returns the text of the register link.</summary>
    public async Task<string> GetRegisterLinkTextAsync() =>
        (await RegisterLink.InnerTextAsync()).Trim();

    /// <summary>Clicks the "Register" link.</summary>
    public async Task ClickRegisterLinkAsync() =>
        await RegisterLink.ClickAsync();
}

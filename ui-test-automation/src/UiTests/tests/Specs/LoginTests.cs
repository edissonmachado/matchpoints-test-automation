using UiTests.Framework.Fixtures;
using UiTests.Framework.Pages;
using UiTests.Framework.Utils;
using Xunit;
using Xunit.Abstractions;

namespace UiTests.Tests.Specs;

/// <summary>
/// UI tests for the MatchPoints login page.
///
/// Entry point: http://localhost/matchpoints-demo/login
/// Corresponding source: Web/src/pages/LoginPage.tsx
///
/// Prerequisites:
///   - Application is running (docker-compose up or local dev server)
///   - A valid admin and/or player account exists in the database
///   - Credentials are configured in appsettings.dev.json or environment variables
/// </summary>
public class LoginTests(PlaywrightFixture fixture, ITestOutputHelper output) : TestBase(fixture, output)
{
    private LoginPage _loginPage = null!;

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        _loginPage = new LoginPage(Page);
    }

    // -------------------------------------------------------------------------
    // Page load / rendering
    // -------------------------------------------------------------------------

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task LoginPage_LoadsSuccessfully()
    {
        // Act
        await _loginPage.GoToAsync(Settings.TenantSlug);

        // Assert: the page title heading is visible
        var isLoaded = await _loginPage.IsLoadedAsync();
        Assert.True(isLoaded, "Login heading should be visible after navigation.");
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task LoginPage_Url_ContainsTenantSlugAndLoginSegment()
    {
        await _loginPage.GoToAsync(Settings.TenantSlug);

        Assert.Contains(Settings.TenantSlug, Page.Url);
        Assert.Contains("login", Page.Url);
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task LoginPage_Shows_EmailAndPasswordFields()
    {
        await _loginPage.GoToAsync(Settings.TenantSlug);

        // Both inputs should be present and visible
        await Page.Locator("#email").WaitForAsync(new() { State = Microsoft.Playwright.WaitForSelectorState.Visible });
        await Page.Locator("#password").WaitForAsync(new() { State = Microsoft.Playwright.WaitForSelectorState.Visible });

        Assert.True(await Page.Locator("#email").IsVisibleAsync(), "Email input should be visible.");
        Assert.True(await Page.Locator("#password").IsVisibleAsync(), "Password input should be visible.");
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task LoginPage_Shows_SubmitButtonEnabled()
    {
        await _loginPage.GoToAsync(Settings.TenantSlug);

        var enabled = await _loginPage.IsSubmitEnabledAsync();
        Assert.True(enabled, "Submit button should be enabled before the form is submitted.");
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task LoginPage_Shows_RegisterLink()
    {
        await _loginPage.GoToAsync(Settings.TenantSlug);

        var text = await _loginPage.GetRegisterLinkTextAsync();
        Assert.False(string.IsNullOrWhiteSpace(text), "Register link should have visible text.");
    }

    // -------------------------------------------------------------------------
    // Form validation (invalid credentials)
    // -------------------------------------------------------------------------

    [Fact]
    [Trait("Category", "Regression")]
    public async Task Login_WithInvalidCredentials_ShowsErrorMessage()
    {
        await _loginPage.GoToAsync(Settings.TenantSlug);

        // Submit with credentials that will not match any account
        await _loginPage.LoginAsync("nonexistent@example.com", "WrongPassword123!");

        // Wait for the error element to appear (the API responds asynchronously)
        await _loginPage.ErrorMessage.WaitForAsync(timeoutMs: 10_000);

        var isErrorVisible = await _loginPage.ErrorMessage.IsVisibleAsync();
        Assert.True(isErrorVisible, "An error message should be displayed after a failed login attempt.");
    }

    [Fact]
    [Trait("Category", "Regression")]
    public async Task Login_WithEmptyCredentials_DoesNotSubmit()
    {
        await _loginPage.GoToAsync(Settings.TenantSlug);

        // Click submit without filling in anything
        await _loginPage.ClickSubmitAsync();

        // The browser's native validation should prevent submission;
        // the URL should remain on the login page.
        await Task.Delay(500); // allow any navigation to start

        Assert.True(Page.Url.Contains("login"),
            "URL should remain on the login page when the form is submitted empty.");
    }

    // -------------------------------------------------------------------------
    // Happy path (requires real credentials in config)
    // -------------------------------------------------------------------------

    [Fact]
    [Trait("Category", "Authentication")]
    public async Task Login_WithValidAdminCredentials_RedirectsToHome()
    {
        var email    = Settings.Credentials.AdminEmail;
        var password = Settings.Credentials.AdminPassword;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            Output.WriteLine("Skipping: AdminEmail / AdminPassword not configured in appsettings.");
            return;
        }

        await _loginPage.GoToAsync(Settings.TenantSlug);
        await _loginPage.LoginAsync(email, password);

        // Wait specifically until the browser leaves /login.
        // Waiting for "/{tenantSlug}/" is not enough because the initial login URL already contains it.
        await WaitHelpers.WaitForUrlNotContainingFragmentAsync(Page, "login", timeoutMs: 15_000);

        Assert.False(Page.Url.Contains("login"),
            "User should be redirected away from the login page after successful authentication.");
    }

    [Fact]
    [Trait("Category", "Authentication")]
    public async Task Login_WithValidPlayerCredentials_RedirectsToHome()
    {
        var email    = Settings.Credentials.PlayerEmail;
        var password = Settings.Credentials.PlayerPassword;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            Output.WriteLine("Skipping: PlayerEmail / PlayerPassword not configured in appsettings.");
            return;
        }

        await _loginPage.GoToAsync(Settings.TenantSlug);
        await _loginPage.LoginAsync(email, password);

        await WaitHelpers.WaitForUrlNotContainingFragmentAsync(Page, "login", timeoutMs: 15_000);

        Assert.False(Page.Url.Contains("login"),
            "Player should be redirected after successful login.");
    }

    // -------------------------------------------------------------------------
    // Navigation
    // -------------------------------------------------------------------------

    [Fact]
    [Trait("Category", "Navigation")]
    public async Task RegisterLink_NavigatesToRegisterPage()
    {
        await _loginPage.GoToAsync(Settings.TenantSlug);
        await _loginPage.ClickRegisterLinkAsync();

        await WaitHelpers.WaitForUrlFragmentAsync(Page, "register", timeoutMs: 5_000);

        Assert.True(Page.Url.Contains("register"),
            "Clicking the register link should navigate to the registration page.");
    }

    [Fact]
    [Trait("Category", "Navigation")]
    public async Task HomepageEntryPoint_RedirectsToTenantPage()
    {
        // Verify the configured entry point resolves correctly
        await Page.GotoAsync(TenantPath(""), new Microsoft.Playwright.PageGotoOptions
        {
            WaitUntil = Microsoft.Playwright.WaitUntilState.NetworkIdle,
        });

        // The root tenant path should load (may redirect to login or home depending on auth state)
        Assert.True(Page.Url.Contains(Settings.TenantSlug),
            "Entry point should include the tenant slug in the URL.");
    }
}

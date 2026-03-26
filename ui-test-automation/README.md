# MatchPoints — UI Test Automation

Playwright + C# (.NET 8) + xUnit end-to-end test suite for the MatchPoints web application.

---

## Folder Structure

```
Tests/ui-test-automation/
├── UiTests.sln
├── README.md
└── src/
    └── UiTests/
        ├── UiTests.csproj
        ├── config/
        │   ├── appsettings.json          ← shared defaults
        │   ├── appsettings.dev.json      ← local dev overrides (headless=false, credentials)
        │   └── appsettings.staging.json  ← staging environment
        ├── framework/
        │   ├── Configuration/
        │   │   ├── TestSettings.cs       ← typed config model
        │   │   └── ConfigurationLoader.cs
        │   ├── Fixtures/
        │   │   ├── PlaywrightFixture.cs  ← browser lifecycle (shared per class)
        │   │   └── TestBase.cs           ← per-test page + tracing setup
        │   ├── Pages/
        │   │   ├── BasePage.cs           ← navigation helpers
        │   │   └── LoginPage.cs          ← Page Object Model for /login
        │   ├── Components/
        │   │   └── ErrorMessage.cs       ← reusable .error component wrapper
        │   └── Utils/
        │       ├── WaitHelpers.cs        ← network idle, URL wait, polling
        │       └── ScreenshotHelper.cs   ← screenshot capture
        └── tests/
            └── Specs/
                └── LoginTests.cs         ← login page test cases
```

---

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 8.0+ |
| Node.js | 18+ (for Playwright browser install) |
| Docker | Running stack (`docker-compose up`) |

---

## Setup

### 1. Install dependencies

```bash
cd Tests/ui-test-automation
dotnet restore src/UiTests/UiTests.csproj
```

### 2. Install Playwright browsers

Playwright requires browser binaries. Run the install script **once** after the first build:

```bash
# Build first so the script is available
dotnet build src/UiTests/UiTests.csproj

# Install Chromium (default), Firefox, and WebKit
pwsh src/UiTests/bin/Debug/net8.0/playwright.ps1 install

# Or install only the browser you need
pwsh src/UiTests/bin/Debug/net8.0/playwright.ps1 install chromium
```

> On Linux/macOS, also install system dependencies:
> ```bash
> pwsh playwright.ps1 install-deps
> ```

---

## Configuration

Config is layered JSON, resolved in this order (later wins):

1. `config/appsettings.json` — shared defaults
2. `config/appsettings.{TEST_ENV}.json` — environment overrides
3. `UITESTS_` environment variables

### Active Environment

Set the `TEST_ENV` environment variable (default: `dev`):

```bash
TEST_ENV=staging dotnet test
```

### Credentials

Add real credentials to `config/appsettings.dev.json` (never commit passwords):

```json
{
  "Credentials": {
    "AdminEmail": "admin@matchpoints.dev",
    "AdminPassword": "YourPassword",
    "PlayerEmail": "player@matchpoints.dev",
    "PlayerPassword": "YourPassword"
  }
}
```

Or use environment variables:

```bash
UITESTS_Credentials__AdminEmail=admin@matchpoints.dev
UITESTS_Credentials__AdminPassword=secret dotnet test
```

### Browser Options

| Key | Default | Description |
|-----|---------|-------------|
| `Browser.BrowserType` | `chromium` | `chromium`, `firefox`, `webkit` |
| `Browser.Headless` | `true` | `false` to see the browser during test run |
| `Browser.SlowMo` | `0` | Milliseconds between actions (useful for debugging) |
| `Browser.Timeout` | `30000` | Default timeout in ms |
| `Browser.ScreenshotsPath` | `screenshots` | Directory for captured screenshots |
| `Browser.TracesPath` | `traces` | Directory for Playwright trace archives |

---

## Running Tests

### All tests

```bash
cd Tests/ui-test-automation
dotnet test src/UiTests/UiTests.csproj
```

### Filter by category

```bash
# Smoke tests only
dotnet test --filter "Category=Smoke"

# All authentication tests
dotnet test --filter "Category=Authentication"

# Single test by name
dotnet test --filter "DisplayName~LoginPage_LoadsSuccessfully"
```

### Run headed (see the browser)

The `dev` environment already sets `Headless: false`:

```bash
TEST_ENV=dev dotnet test
```

Or override just the headless flag:

```bash
UITESTS_Browser__Headless=false dotnet test
```

### Run with a specific browser

```bash
UITESTS_Browser__BrowserType=firefox dotnet test
```

### Parallel execution

Tests in different classes run in parallel by default (xUnit parallel collections).
Tests within the same class run sequentially (they share a browser instance).

To disable parallelism for debugging:

```bash
dotnet test -- xUnit.MaxParallelThreads=1
```

---

## Debugging

### View Playwright traces

After a test run, traces are saved to `src/UiTests/bin/Debug/net8.0/traces/`.

Open them in the Playwright Trace Viewer:

```bash
pwsh playwright.ps1 show-trace traces/trace_20240101_120000_000.zip
```

Traces include screenshots, network requests, console logs, and DOM snapshots at every step.

### View screenshots

Screenshots are saved to `src/UiTests/bin/Debug/net8.0/screenshots/`.

### Run with verbose output

```bash
dotnet test --logger "console;verbosity=detailed"
```

### Use SlowMo for step-by-step watching

```bash
UITESTS_Browser__Headless=false UITESTS_Browser__SlowMo=500 dotnet test
```

---

## Adding New Tests

1. Create a new `*Tests.cs` file in `tests/Specs/`
2. Inherit from `TestBase` and inject `PlaywrightFixture` + `ITestOutputHelper`
3. Create or reuse Page Objects from `framework/Pages/`

```csharp
public class TournamentsTests : TestBase
{
    public TournamentsTests(PlaywrightFixture fixture, ITestOutputHelper output)
        : base(fixture, output) { }

    [Fact]
    public async Task TournamentsPage_LoadsList()
    {
        await Page.GotoAsync(TenantPath("tournaments"));
        // ... assertions
    }
}
```

---

## CI Integration

Example GitHub Actions step:

```yaml
- name: Run UI Tests
  working-directory: Tests/ui-test-automation
  env:
    TEST_ENV: staging
    UITESTS_Credentials__AdminEmail: ${{ secrets.ADMIN_EMAIL }}
    UITESTS_Credentials__AdminPassword: ${{ secrets.ADMIN_PASSWORD }}
  run: |
    dotnet restore src/UiTests/UiTests.csproj
    dotnet build src/UiTests/UiTests.csproj --no-restore
    pwsh src/UiTests/bin/Release/net8.0/playwright.ps1 install --with-deps chromium
    dotnet test src/UiTests/UiTests.csproj --no-build --filter "Category=Smoke"
```

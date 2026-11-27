# ScrapeBot

ScrapeBot is a C# browser-automation library built on Selenium WebDriver. Its core project defines the bot-facing API, while the Selenium project supplies the browser implementation. The repository is currently developing its V2 feature set; it is not yet published as a NuGet package.

## V2 highlights

- Async browser and element operations, with cancellation-token support.
- Element lookup at the page or nested-element level, including multiple results and optional lookup with `TryFind`.
- Waits for element conditions, page load, and URL fragments.
- Retry helpers with configurable attempt count, fixed delay, and a final-failure callback.
- Element state and HTML access, JavaScript execution, and smooth scrolling.
- JSON and Excel data exporters.
- `AmazonBot`, a reliable end-to-end demo/reference bot showing search, extraction, and export.

## Requirements

- .NET 9 SDK
- Google Chrome installed for the Amazon demo (other providers are available in the library)
- Internet access and a reachable Amazon Egypt site for the live demo

Selenium Manager resolves a matching WebDriver when needed. The Brave provider currently uses a development-machine-specific executable path and needs configuration before use elsewhere.

## Build and run the demo

From the repository root:

```powershell
dotnet build Apps/ScrapeBot.ConsoleApp/ScrapeBot.ConsoleApp.csproj
dotnet run --project Apps/ScrapeBot.ConsoleApp/ScrapeBot.ConsoleApp.csproj
```

The console app runs `AmazonBot`: it opens Amazon Egypt in an incognito Chrome session, searches for laptops, collects product-card data, and exports JSON and Excel files beneath the app's output directory (`Exported Data`). Amazon can change its markup or availability, so the demo requires a working network connection and may need selector updates if the site changes.

## Use ScrapeBot from C#

Add project references to `ScrapeBot.Core` and `ScrapeBot.Selenium`:

```csharp
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.BrowserProvider.Providers;

var browser = new ChromeProvider();
browser.WithIncognito();
var bot = new Bot(new SeleniumEngine(browser));

try
{
    await bot.StartAsync();
    await bot.NavigateAsync("https://example.com");

    Console.WriteLine(await bot.GetWindowTitleAsync());
    var heading = await bot.FindAsync("css=h1");
    Console.WriteLine(await heading.GetTextAsync());

    var link = await bot.FindAsync("css=a");
    await link.ClickAsync();
}
finally
{
    await bot.QuitAsync();
}
```

`StartAsync()` opens the browser session. `StopAsync()` closes the current window; `QuitAsync()` terminates the browser session.

### Finding elements

`FindAsync` returns one element, `FindManyAsync` returns all matches, and `TryFindAsync` returns `null` when an optional element is absent. Element objects support the same lookup methods for searching within an element.

| Format | Example | Meaning |
| --- | --- | --- |
| CSS (default) | `#login` or `button.primary` | CSS selector |
| Explicit CSS | `css=#login` | CSS selector |
| ID | `id=login` | Element ID |
| XPath | `xpath=//button[@type='submit']` | XPath expression |
| Text | `text=Sign in` | Exact text selector |

### Waits, retries, and exports

- `WaitForElementAsync` supports `Visible`, `Enabled`, `Exists`, and `TextContains` conditions.
- `WaitForPageLoadAsync` and `WaitForURLContainsAsync` cover common navigation waits.
- `RetryAsync` retries an operation using a configurable attempt count and fixed delay; it does not currently provide exponential backoff.
- `ExportJson` and `ExportToExcel` write data under `Exported Data` in the application's output directory.
- `TakeScreenshotAsync` returns PNG bytes. Screenshots are explicit; they are not automatically captured on failure.

### Thread safety

The Selenium browser and wait engines use the same WebDriver session, and Selenium WebDriver is not thread-safe. Do not run overlapping operations through the same `Bot`/`SeleniumEngine` session, even when calling async APIs. For parallel browser work, create a separate bot and browser session per worker. This limitation is specific to the shared Selenium engine/session; it is not a blanket claim that every ScrapeBot helper is unsafe to use concurrently.

## Project layout

```text
Apps/
  ScrapeBot.ConsoleApp/   Console app and Amazon demo bot
Src/
  ScrapeBot.Core/         Bot API, abstractions, waits/retries, exporters
  ScrapeBot.Selenium/     Selenium browser, element, locator, and wait engines
notes/                    Development and project notes
tests/                    Reserved test-project directory (no test sources yet)
```

## Current limitations

- Selenium is the implemented browser backend. Brave's executable path is not portable as currently configured.
- The Amazon example is a reference/demo workflow, not a configurable general-purpose scraper; site changes can affect it.
- Retry delay is fixed, and screenshots are not automatically attached to failures.
- No test sources, CI workflow, or NuGet packages are currently included in the repository.
- V2 does not include proxy/profile management, browser-session concurrency, queues, rate limiting, plugins, or site adapters.

ScrapeBot is intended for authorized automation. Check a website's terms and applicable rules before automating access to it.

## Development status

See [DEVLOG.md](DEVLOG.md) for the V2 implementation status and possible V3 direction.

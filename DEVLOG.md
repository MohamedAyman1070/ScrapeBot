# ScrapeBot development log

This log records the implementation present in the repository. V2 is the current development scope, not a claim that a V2 release has shipped.

## V2 — implemented

- Added async browser controls and element APIs, including cancellation-token parameters.
- Added page-level and nested `FindAsync`, `FindManyAsync`, and `TryFindAsync` lookup. `TryFindAsync` supports expected absence without treating it as an error.
- Added element text, attribute, HTML, tag, visibility, enabled, clickability, and text-check operations.
- Added waits for element conditions (`Visible`, `Enabled`, `Exists`, `TextContains`), page load, and URL fragments.
- Added retry helpers for operations with or without a result, configurable attempts and fixed delay, cancellation, and a final-failure callback.
- Added path-aware `ElementNotFoundException` messages to help identify where a lookup failed.
- Added JSON and Excel data exporters.
- Added JavaScript execution and a scrolling helper.
- Added the Amazon Egypt example bot. It searches for products, extracts product-card fields, and exports the results as JSON and Excel. `AmazonBot` is the recommended reliable end-to-end demo/reference workflow; it still depends on network access and Amazon's current page structure.

## V2 — remaining gaps and limitations

- Automatic screenshot-on-failure handling is not implemented. Screenshots can be requested explicitly.
- Retries use a fixed delay; exponential backoff is not implemented.
- The projects target .NET 9 and are not published as NuGet packages.
- The Brave provider uses a development-machine-specific executable path.
- The Amazon scraper is an example rather than a configurable, general-purpose scraping framework; external site changes may require selector adjustments.
- Proxy and profile abstractions, concurrency/session management, job queues, rate limiting, plugins, and site adapters remain outside V2.

## Thread-safety note — Selenium engines

The Selenium browser driver and wait engine operate on the same WebDriver session. Selenium WebDriver is not thread-safe, so calls made through a single `Bot`/`SeleniumEngine` session must be serialized; do not overlap browser or wait operations from multiple threads/tasks. The async method shape does not make a shared WebDriver safe for concurrent access. Use an independent bot and browser session for each parallel worker. This note is scoped to the Selenium-backed engines and their shared session, not a blanket statement about every ScrapeBot feature or helper.

## Possible V3 direction

These are ideas from the project notes, not committed V3 promises:

- Browser profiles/session storage and cookie import/export.
- Challenge handling through an `IChallengeHandler`.
- Higher-level extraction helpers, including tables, pagination, and infinite scroll.
- Download management and structured `ILogger` integration.
- Automatic screenshots on failure.
- Proxy support and managed concurrency, queues, and rate limiting.
- Plugins, site adapters, and possible Appium support.

## Development history

The available Git history shows the work progressing through the core abstractions, Selenium integration, element interaction, then later async operations and utilities. The history does not establish a published release or release date, so this log does not assign dates or claim a release has shipped.

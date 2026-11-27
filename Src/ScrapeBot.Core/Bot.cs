
using System.Globalization;
using ScrapeBot.Core.DataExporters;

namespace ScrapeBot.Core;

public class Bot
{
    private readonly IBrowserDriver _browserDriver;
    private readonly ILocator _locator;
    private readonly IWaitEngine _waitEngine;
    private readonly IRetryEngine _retryEngine;

    public Bot(IBrowserEngine browserEngine)
    {
        _browserDriver = browserEngine.GetDriver();
        _locator = browserEngine.GetLocator();
        _waitEngine = browserEngine.GetWaitEngine();
        _retryEngine = new RetryEngine();
    }

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.OpenAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.CloseAsync(cancellationToken);
    }

    public Task NavigateAsync(string url, CancellationToken cancellationToken = default)
    {
        return _browserDriver.NavigateAsync(url, cancellationToken);
    }

    public Task BackAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.BackAsync(cancellationToken);
    }

    public Task ForwardAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.ForwardAsync(cancellationToken);
    }

    public Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.RefreshAsync(cancellationToken);
    }
    public Task<string> GetCurrentUrlAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.GetCurrentUrlAsync(cancellationToken);
    }
    public Task<string> GetWindowTitleAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.GetWindowTitleAsync(cancellationToken);
    }
    public Task<byte[]> TakeScreenshotAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.TakeScreenshotAsync(cancellationToken);
    }
    public Task QuitAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.QuitAsync(cancellationToken);
    }

    public Task<IElement> FindAsync(string selector, string? name = null, CancellationToken cancellationToken = default)
    {
        return _locator.FindAsync(selector, name, cancellationToken);
    }
    public Task<IElement?> TryFindAsync(string selector, string? name = null, CancellationToken cancellationToken = default)
    {
        return _locator.TryFindAsync(selector, name, cancellationToken);
    }
    public Task<IReadOnlyList<IElement>> FindManyAsync(string selector, string? name = null, CancellationToken cancellationToken = default)
    {
        return _locator.FindManyAsync(selector, name, cancellationToken);
    }

    public Task<string> GetPageSourceAsync(CancellationToken cancellationToken = default)
    {
        return _browserDriver.GetPageSourceAsync(cancellationToken);
    }
    public Task<IElement> WaitForElementAsync(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3, CancellationToken cancellationToken = default)
    {
        return _waitEngine.WaitForElementAsync(selector, condition, timeoutInSeconds, cancellationToken);
    }
    public Task WaitForPageLoadAsync(int timeoutInSeconds = 3, CancellationToken cancellationToken = default)
    {
        return _waitEngine.WaitForPageLoadAsync(timeoutInSeconds, cancellationToken);
    }
    public Task WaitForURLContainsAsync(string urlFragment, int timeoutInSeconds = 3, CancellationToken cancellationToken = default)
    {
        return _waitEngine.WaitForURLContainsAsync(urlFragment, timeoutInSeconds, cancellationToken);
    }
    public Task RetryAsync(Func<Task> func, int attempts = 3, Func<Exception, Task>? onFailure = null, int delayMs = 500, CancellationToken cancellationToken = default)
    {
        return _retryEngine.RetryAsync(func, attempts, onFailure, delayMs, cancellationToken);
    }
    public Task<T> RetryAsync<T>(Func<Task<T>> func, int attempts = 3, Func<Exception, Task>? onFailure = null, int delayMs = 500, CancellationToken cancellationToken = default)
    {
        return _retryEngine.RetryAsync(func, attempts, onFailure, delayMs, cancellationToken);
    }

    public Task ExportToExcel<T>(IReadOnlyList<T> data, string fileName, CancellationToken ct = default)
    {
        return ExcelExporter.Export(data, fileName, ct);
    }
    public Task ExportJson<T>(IReadOnlyList<T> data, string fileName, CancellationToken ct = default)
    {
        return JsonExporter.Export(data, fileName, ct);
    }

    public Task ExecuteScript(string script)
    {
        return _browserDriver.ExecuteScript(script);
    }
    public Task ScrollFor(int durationTimeInMS, int timeBetweenEachInMS = 300)
    {
        string script = "setInterval(() => {" +
            "window.scrollBy({" +
                "top: document.body.scrollHeight," +
                "behavior: 'smooth'" +
            "});" +

            "const startTime = Date.now();" +
            $"if (Date.now() - startTime >= {durationTimeInMS})" +
                    "{clearInterval(scrollInterval);}" +

            $"}},{timeBetweenEachInMS});";

        return ExecuteScript(script);
    }

    // public Task<T> WaitForAsync<T>(Func<Task<T>> func, int timeoutInSeconds = 3, CancellationToken cancellationToken = default)
    // {
    //     return _waitEngine.WaitForAsync(func, timeoutInSeconds, cancellationToken);
    // }
}

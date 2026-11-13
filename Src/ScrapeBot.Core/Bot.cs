
using System.Globalization;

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

    public Task StartAsync()
    {
        return _browserDriver.OpenAsync();
    }

    public Task StopAsync()
    {
        return _browserDriver.CloseAsync();
    }

    public Task NavigateAsync(string url)
    {
        return _browserDriver.NavigateAsync(url);
    }

    public Task BackAsync()
    {
        return _browserDriver.BackAsync();
    }

    public Task ForwardAsync()
    {
        return _browserDriver.ForwardAsync();
    }

    public Task RefreshAsync()
    {
        return _browserDriver.RefreshAsync();
    }
    public Task<string> GetCurrentUrlAsync()
    {
        return _browserDriver.GetCurrentUrlAsync();
    }
    public Task<string> GetWindowTitleAsync()
    {
        return _browserDriver.GetWindowTitleAsync();
    }
    public Task<byte[]> TakeScreenshotAsync()
    {
        return _browserDriver.TakeScreenshotAsync();
    }
    public Task QuitAsync()
    {
        return _browserDriver.QuitAsync();
    }

    public Task<IElement> FindAsync(string selector, string? name = null)
    {
        return _locator.FindAsync(selector, name);
    }
    public Task<IElement?> TryFindAsync(string selector, string? name = null)
    {
        return _locator.TryFindAsync(selector, name);
    }
    public Task<IEnumerable<IElement>> FindAllAsync(string selector, string? name = null)
    {
        return _locator.FindManyAsync(selector, name);
    }

    public Task<string> GetPageSourceAsync()
    {
        return _browserDriver.GetPageSourceAsync();
    }
    public Task<IElement> WaitForElementAsync(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3)
    {
        return _waitEngine.WaitForElementAsync(selector, condition, timeoutInSeconds);
    }
    public async Task<Bot> WaitForPageLoadAsync(int timeoutInSeconds = 3)
    {
        await _waitEngine.WaitForPageLoadAsync(timeoutInSeconds);
        return this;
    }
    public async Task<Bot> WaitForURLContainsAsync(string urlFragment, int timeoutInSeconds = 3)
    {
        await _waitEngine.WaitForURLContainsAsync(urlFragment, timeoutInSeconds);
        return this;
    }
    public Task RetryAsync(Func<Task> func, int attempts = 3, Action? onFailure = null, int delayMs = 500)
    {
        return _retryEngine.RetryAsync(func, attempts, onFailure, delayMs);
    }
    public Task<T> RetryAsync<T>(Func<Task<T>> func, int attempts = 3, Action? onFailure = null, int delayMs = 500)
    {
        return _retryEngine.RetryAsync(func, attempts, onFailure, delayMs);
    }
    public Task<T> WaitForAsync<T>(Func<Task<T>> func, int timeoutInSeconds = 3)
    {
        return _waitEngine.WaitForAsync(func, timeoutInSeconds);
    }
}

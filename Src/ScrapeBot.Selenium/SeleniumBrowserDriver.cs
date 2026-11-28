using ScrapeBot.Core;
using ScrapeBot.Selenium.BrowserProvider;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium;

namespace ScrapeBot.Selenium;

public class SeleniumBrowserDriver : IBrowserDriver
{
    private readonly BrowserProviderBase _browserProvider;
    private IWebDriver? _driver;
    private IWebDriver Driver =>
        _driver ?? throw new InvalidOperationException("Call Open() before using the driver.");
    public SeleniumBrowserDriver(BrowserProviderBase browserProvider)
    {
        _browserProvider = browserProvider;
    }

    public Task OpenAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Open, cancellationToken);

    public Task CloseAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Close, cancellationToken);

    public Task NavigateAsync(string url, CancellationToken cancellationToken = default) =>
        Task.Run(() => Navigate(url), cancellationToken);

    public Task BackAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Back, cancellationToken);

    public Task QuitAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Quit, cancellationToken);

    public Task ForwardAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Forward, cancellationToken);

    public Task<string> GetCurrentUrlAsync(CancellationToken cancellationToken = default) =>
        Task.Run(GetCurrentUrl, cancellationToken);

    public Task<string> GetWindowTitleAsync(CancellationToken cancellationToken = default) =>
        Task.Run(GetWindowTitle, cancellationToken);

    public Task RefreshAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Refresh, cancellationToken);

    public Task<byte[]> TakeScreenshotAsync(CancellationToken cancellationToken = default) =>
        Task.Run(TakeScreenshot, cancellationToken);

    public Task<string> GetPageSourceAsync(CancellationToken cancellationToken = default) =>
        Task.Run(GetPageSource, cancellationToken);

    public void Open()
    {
        _driver = _driver ?? _browserProvider.CreateDriver();
    }


    public void Back()
    {
        Driver.Navigate().Back();
    }

    //close current window
    public void Close()
    {
        Driver.Close();
    }

    //terminate browser
    public void Quit()
    {
        Driver.Quit();
        Driver.Dispose();
    }

    public void Forward()
    {
        Driver.Navigate().Forward();
    }

    public string GetCurrentUrl()
    {
        return Driver.Url;
    }

    public string GetWindowTitle()
    {
        return Driver.Title;
    }


    public void Navigate(string url)
    {
        Driver.Navigate().GoToUrl(url);
    }

    public void Refresh()
    {
        Driver.Navigate().Refresh();
    }

    public byte[] TakeScreenshot()
    {
        return Driver.TakeScreenshot().AsByteArray;
    }
    internal IWebDriver GetDriver()
    {
        return Driver;
    }

    public string GetPageSource()
    {
        return Driver.PageSource;
    }

    public Task ExecuteScript(string script)
    {
        return Task.Run(() => Driver
        .ExecuteJavaScript(script));
    }
}

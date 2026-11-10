
using System.Globalization;

namespace ScrapeBot.Core;

public class Bot
{
    private IBrowserDriver _browserDriver;
    private ILocator _locator;
    private IWaitEngine _waitEngine;
    private IRetryEngine _retryEngine;

    public Bot(IBrowserEngine browserEngine)
    {
        _browserDriver = browserEngine.GetDriver();
        _locator = browserEngine.GetLocator();
        _waitEngine = browserEngine.GetWaitEngine();
        _retryEngine = new RetryEngine();
    }
   
    public void Start()
    {
        _browserDriver.Open();
    }

    public void Stop()
    {
        _browserDriver.Close();
    }

    public void Navigate(string url)
    {
        _browserDriver.Navigate(url);
    }

    public void Back()
    {
        _browserDriver.Back();
    }

    public void Forward()
    {
        _browserDriver.Forward();
    }

    public void Refresh()
    {
        _browserDriver.Refresh();
    }
    public string GetCurrentUrl()
    {
        return _browserDriver.GetCurrentUrl();
    }
    public string GetWindowTitle()
    {
        return _browserDriver.GetWindowTitle();
    }
    public byte[] TakeScreenshot()
    {
        return _browserDriver.TakeScreenshot();
    }
    public void Quit()
    {
        _browserDriver.Quit();
    }
    
    public IElement Find(string selector, string? name = null)
    {
        return _locator.Find(selector, name); 
    }
    public IElement? TryFind(string selector, string? name = null)
    {
        return _locator.TryFind(selector, name);
    }
    public IEnumerable<IElement> FindAll(string selector, string? name = null)
    {
        return _locator.FindMany(selector, name);
    }
    
    public string GetPageSource()
    {
        return _browserDriver.GetPageSource();
    }
    public IElement WaitForElement(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3)
    {
        return _waitEngine.WaitForElement(selector, condition, timeoutInSeconds);
    }
    public Bot WaitForPageLoad(int timeoutInSeconds = 3)
    {
        _waitEngine.WaitForPageLoad(timeoutInSeconds);
        return this;
    }
    public Bot WaitForURLContains(string urlFragment, int timeoutInSeconds = 3)
    {
        _waitEngine.WaitForURLContains(urlFragment, timeoutInSeconds);
        return this; 
    }
    public async Task Retry(Action func,int attempts=3, Action? onFailure= null, int delayMs =500)
    {
        await _retryEngine.Retry(() =>
        {
            func();
            return Task.FromResult(true);
        }, attempts, onFailure, delayMs);
    }
    public async Task<T> Retry<T>(Func<T> func,int attempts=3, Action? onFailure= null, int delayMs=500)
    {
        return await _retryEngine.Retry(() =>
        {
            var result = func();
            return Task.FromResult(result);
        } ,  attempts, onFailure, delayMs);
    }
    public T WaitFor<T>(Func<T> func, int timeoutInSeconds=3)
    {
        return _waitEngine.WaitFor(func, timeoutInSeconds);
    }

    public static int ParseAbbreviatedNumber(string input)
    {
        input = input.Trim();
        var multiplier = 1m;

        if (input.EndsWith("K", StringComparison.OrdinalIgnoreCase))
        {
            multiplier = 1_000m;
            input = input[..^1];
        }
        else if (input.EndsWith("M", StringComparison.OrdinalIgnoreCase))
        {
            multiplier = 1_000_000m;
            input = input[..^1];
        }

        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            throw new FormatException($"'{input}' is not a valid rating count.");
        }

        return checked((int)(value * multiplier));
    }
    

}

using ScrapBot.Core;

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
        _retryEngine = browserEngine.GetRetryEngine();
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
    
    public IElement Find(string selector)
    {
        return _locator.Find(selector);
    }
    public IEnumerable<IElement> FindAll(string selector)
    {
        return _locator.FindMany(selector);
    }
    
    public string GetPageSource()
    {
        return _browserDriver.GetPageSource();
    }
    public IElement WaitForElement(string selector, IWaitEngine.Condition condition = IWaitEngine.Condition.Visible, int timeoutInSeconds = 3)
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
    public void Retry(Action func,int attempts=3, Action? onFailure= null)
    {
        _retryEngine.Retry(func,attempts, onFailure);
    }
    public T Retry<T>(Func<T> func,int attempts=3, Action? onFailure= null)
    {
        return _retryEngine.Retry(func,attempts, onFailure);
    }
}

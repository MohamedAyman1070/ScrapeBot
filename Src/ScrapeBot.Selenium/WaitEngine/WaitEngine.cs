using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V151.Audits;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.UI;
using ScrapeBot.Core;
using ScrapeBot.Selenium;

namespace ScrapBot.Selenium.WaitEngine
{
    public class SeleniumWaitEngine : IWaitEngine
    {
        private readonly SeleniumBrowserDriver _driver ;
        private readonly SeleniumLocator    _locator;
        private readonly WebDriverWait _wait ;
        public SeleniumWaitEngine(IBrowserEngine engine)
        {
            _driver = (SeleniumBrowserDriver) engine.GetDriver();
            _locator = (SeleniumLocator)engine.GetLocator();
            _wait = new WebDriverWait(_driver.GetDriver() , TimeSpan.FromSeconds(3));
        }

        public IElement WaitForElement(string selector, IWaitEngine.Condition condition = IWaitEngine.Condition.Visible, int timeoutInSeconds = 3)
        {
            SetTimeout(timeoutInSeconds);            
            return _wait.Until(_ => 
            {
                var el = _locator.Find(selector);
                return CheckElementState(el,condition) ? el : null ;
            }
            );
        }

        public void WaitForPageLoad(int timeoutInSeconds = 3)
        {
            SetTimeout(timeoutInSeconds);
            _wait.Until(_=>((IJavaScriptExecutor)_driver.GetDriver())
            .ExecuteScript("return document.readyState")
            ?.ToString() == "complete");
        }

        public void WaitForURLContains(string urlFragment, int timeoutInSeconds = 3)
        {
            SetTimeout(timeoutInSeconds);
            _wait.Until(_=>_driver.GetCurrentUrl().Contains(urlFragment));
        }

        private void SetTimeout(int seconds)
        {
            _wait.Timeout = TimeSpan.FromSeconds(seconds);
        }
        private bool CheckElementState(IElement element,IWaitEngine.Condition condition)
        {
            return condition switch
                {
                    IWaitEngine.Condition.Exists  => element.IsExist(),
                    IWaitEngine.Condition.Visible => element.IsVisible() ,
                    // IWaitEngine.Condition.Enabled => element.IsEnabled(),
                    _ => false
                };
        }
    }
}
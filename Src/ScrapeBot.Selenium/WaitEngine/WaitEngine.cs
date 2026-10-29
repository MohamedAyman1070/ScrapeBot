using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.WaitEngine;

namespace ScrapBot.Selenium.WaitEngine
{
    public class SeleniumWaitEngine : IWaitEngine
    {
        private readonly SeleniumBrowserDriver _driver ;
        private readonly SeleniumLocator    _locator;
        private WebDriverWait? _wait;
        private WebDriverWait Wait => _wait ??= new WebDriverWait(_driver.GetDriver(), TimeSpan.FromSeconds(3));

        public SeleniumWaitEngine(SeleniumBrowserDriver driver, SeleniumLocator locator)
        {
            _driver = driver;
            _locator = locator;
        }

        public T WaitFor<T>(Func<T> func, int timeoutInSeconds = 3)
        {
            SetTimeout(timeoutInSeconds);
            return _wait.Until(_=>func());
        }

        public IElement WaitForElement(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3)
        {
            SetTimeout(timeoutInSeconds);            
            return Wait.Until(_ => 
            {
                var el = _locator.Find(selector);
                return ElementStateChecker.Check(el,condition) ? el : null ;
            }
            );
        }

        public void WaitForPageLoad(int timeoutInSeconds = 3)
        {
            SetTimeout(timeoutInSeconds);
            Wait.Until(_=>((IJavaScriptExecutor)_driver.GetDriver())
            .ExecuteScript("return document.readyState")
            ?.ToString() == "complete");
        }

        public void WaitForURLContains(string urlFragment, int timeoutInSeconds = 3)
        {
            SetTimeout(timeoutInSeconds);
            Wait.Until(_=>_driver.GetCurrentUrl().Contains(urlFragment));
        }

        private void SetTimeout(int seconds)
        {
            Wait.Timeout = TimeSpan.FromSeconds(seconds);
        }
       
    }
}
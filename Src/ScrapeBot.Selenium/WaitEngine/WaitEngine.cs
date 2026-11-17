using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V151.Audits;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.UI;
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.WaitEngine;

namespace ScrapBot.Selenium.WaitEngine
{
    // Not thread-safe: one engine per bot. Timeout is mutated per call.
    public class SeleniumWaitEngine : IWaitEngine
    {
        private readonly SeleniumBrowserDriver _driver;
        private readonly SeleniumLocator _locator;
        private readonly WebDriverWait _wait;
        public SeleniumWaitEngine(SeleniumBrowserDriver driver, SeleniumLocator locator)
        {
            _driver = driver;
            _locator = locator;
            _wait = new WebDriverWait(_driver.GetDriver(), TimeSpan.FromSeconds(3));
        }

        public IElement WaitForElement(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3, CancellationToken ct = default)
        {
            SetTimeout(timeoutInSeconds);
            return _wait.Until(_ =>
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    var el = _locator.Find(selector);
                    return ElementStateChecker.Check((SeleniumElement)el, condition) ? el : null;
                }
                catch (Exception e)
                {
                    return null;
                }

            }
            );
        }

        public Task<IElement> WaitForElementAsync(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3, CancellationToken cancellationToken = default)
        {
            return Task.Run(
                () =>
                {
                    return WaitForElement(selector, condition, timeoutInSeconds);
                }, cancellationToken
            );
        }

        public void WaitForPageLoad(int timeoutInSeconds = 3, CancellationToken ct = default)
        {
            SetTimeout(timeoutInSeconds);
            _wait.Until(_ =>
            {
                ct.ThrowIfCancellationRequested();
                return ((IJavaScriptExecutor)_driver.GetDriver())
            .ExecuteScript("return document.readyState")
            ?.ToString() == "complete";
            });
        }

        public Task WaitForPageLoadAsync(int timeoutInSeconds = 3, CancellationToken cancellationToken = default)
        {
            return Task.Run(
                () =>
                    WaitForPageLoad(timeoutInSeconds, cancellationToken)
                , cancellationToken
            );
        }

        public void WaitForURLContains(string urlFragment, int timeoutInSeconds = 3, CancellationToken ct = default)
        {
            SetTimeout(timeoutInSeconds);
            _wait.Until(_ =>
            {
                ct.ThrowIfCancellationRequested();
                return _driver.GetCurrentUrl().Contains(urlFragment);
            });
        }

        public Task WaitForURLContainsAsync(string urlFragment, int timeoutInSeconds = 3, CancellationToken cancellationToken = default)
        {
            return Task.Run(() =>
                WaitForURLContains(urlFragment, timeoutInSeconds, cancellationToken)
            , cancellationToken);
        }

        private void SetTimeout(int seconds)
        {
            _wait.Timeout = TimeSpan.FromSeconds(seconds);
        }

    }
}
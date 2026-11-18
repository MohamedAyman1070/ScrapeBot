using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ScrapeBot.Core;
using ScrapeBot.Core.exceptions;

namespace ScrapeBot.Selenium.WaitEngine
{
    public class SeleniumWaitEngine : IWaitEngine
    {
        private readonly SeleniumBrowserDriver _driver;
        private readonly SeleniumLocator _locator;

        public SeleniumWaitEngine(SeleniumBrowserDriver driver, SeleniumLocator locator)
        {
            _driver = driver;
            _locator = locator;
        }

        public IElement WaitForElement(
            string selector,
            Condition condition = Condition.Visible,
            int timeoutInSeconds = 3,
            CancellationToken ct = default)
        {
            var wait = CreateWait(timeoutInSeconds);
            return wait.Until(_ =>
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    var element = _locator.Find(selector);
                    return ElementStateChecker.Check((SeleniumElement)element, condition) ? element : null;
                }
                catch (ElementNotFoundException)
                {
                    return null;
                }
            });
        }

        public Task<IElement> WaitForElementAsync(
            string selector,
            Condition condition = Condition.Visible,
            int timeoutInSeconds = 3,
            CancellationToken cancellationToken = default) =>
            Task.Run(
                () => WaitForElement(selector, condition, timeoutInSeconds, cancellationToken),
                cancellationToken);

        public void WaitForPageLoad(int timeoutInSeconds = 3, CancellationToken ct = default)
        {
            var wait = CreateWait(timeoutInSeconds);
            wait.Until(_ =>
            {
                ct.ThrowIfCancellationRequested();
                return ((IJavaScriptExecutor)_driver.GetDriver())
                    .ExecuteScript("return document.readyState")
                    ?.ToString() == "complete";
            });
        }

        public Task WaitForPageLoadAsync(int timeoutInSeconds = 3, CancellationToken cancellationToken = default) =>
            Task.Run(() => WaitForPageLoad(timeoutInSeconds, cancellationToken), cancellationToken);

        public void WaitForURLContains(string urlFragment, int timeoutInSeconds = 3, CancellationToken ct = default)
        {
            var wait = CreateWait(timeoutInSeconds);
            wait.Until(_ =>
            {
                ct.ThrowIfCancellationRequested();
                return _driver.GetCurrentUrl().Contains(urlFragment);
            });
        }

        public Task WaitForURLContainsAsync(
            string urlFragment,
            int timeoutInSeconds = 3,
            CancellationToken cancellationToken = default) =>
            Task.Run(
                () => WaitForURLContains(urlFragment, timeoutInSeconds, cancellationToken),
                cancellationToken);

        private WebDriverWait CreateWait(int timeoutInSeconds) =>
            new(_driver.GetDriver(), TimeSpan.FromSeconds(timeoutInSeconds));
    }
}

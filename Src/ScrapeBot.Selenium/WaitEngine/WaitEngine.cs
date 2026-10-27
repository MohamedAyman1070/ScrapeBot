using OpenQA.Selenium.Support.UI;
using ScrapeBot.Core;
using ScrapeBot.Selenium;

namespace ScrapBot.Selenium.WaitEngine
{
    public class SeleniumWaitEngine : IWaitEngine
    {
        private SeleniumBrowserDriver Driver ;
        private SeleniumLocator    Locator;
        public SeleniumWaitEngine(SeleniumEngine engine)
        {
            Driver = (SeleniumBrowserDriver) engine.GetDriver();
            Locator = (SeleniumLocator)engine.GetLocator();
        }

        public IElement WaitForElement(string selector, IWaitEngine.Condition condition = IWaitEngine.Condition.Visible, int timeoutInSeconds = 3)
        {
            WebDriverWait wait = new WebDriverWait(Driver.GetDriver() , TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(_ => 
            {
                return Locator.Find(selector);
            }
            );
        }

        public void WaitForPageLoad(int timeoutInSeconds = 3)
        {
            throw new NotImplementedException();
        }

        public void WaitForURLContains(string urlFragment, int timeoutInSeconds = 3)
        {
            throw new NotImplementedException();
        }
    }
}
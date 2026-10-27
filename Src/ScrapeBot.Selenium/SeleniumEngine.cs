using ScrapBot.Selenium.WaitEngine;
using ScrapeBot.Core;
using ScrapeBot.Selenium.BrowserProvider;

namespace ScrapeBot.Selenium
{
    public class SeleniumEngine: IBrowserEngine
    {
        private readonly SeleniumBrowserDriver _browserDriver;
        private readonly SeleniumLocator _locator;
        private readonly SeleniumWaitEngine _waitEngine;

        public SeleniumEngine(BrowserProviderBase browserProvider)
        {
            _browserDriver = new SeleniumBrowserDriver(browserProvider);
            _locator = new SeleniumLocator(_browserDriver);
            _waitEngine = new SeleniumWaitEngine(_browserDriver, _locator);
        }

        public IBrowserDriver GetDriver()
        {
            return _browserDriver;
        }

        /*
        Lack of implementation
        */
        public ILocator GetLocator()
        {
            return _locator;
        }
        public SeleniumWaitEngine GetWaitEngine()
        {
            return _waitEngine;
        }
    }
}
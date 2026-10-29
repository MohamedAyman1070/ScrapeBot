using OpenQA.Selenium;
using ScrapeBot.Core;

namespace ScrapeBot.Selenium
{
    public class SeleniumLocator : ILocator
    {
        private SeleniumBrowserDriver _browserDriver;

        public SeleniumLocator(SeleniumBrowserDriver browserDriver)
        {
            _browserDriver = browserDriver;
        }
        public IElement Find(string selector)
        {
            var element = _browserDriver.GetDriver().FindElement(SelectorParser.Parse(selector));
            return new SeleniumElement(element);
        }

        public IEnumerable<IElement> FindMany(string selector)
        {
            return _browserDriver.GetDriver().FindElements(SelectorParser.Parse(selector)).Select(e => (IElement)new SeleniumElement(e)).ToList();
        }

       
    }
}
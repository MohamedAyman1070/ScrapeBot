using OpenQA.Selenium;
using ScrapeBot.Core;

namespace ScrapeBot.Selenium
{
    public class SeleniumElement : IElement
    {
        private readonly IWebElement _element;
        public SeleniumElement(IWebElement element) => _element = element;
        public void Click()
        {
            _element.Click();
        }

        public bool ContainText(string text)
        {
            throw new NotImplementedException();
        }

        public IElement Find(string selector)
        {
            return new SeleniumElement(_element.FindElement(SelectorParser.Parse(selector)));
        }

        public IEnumerable<IElement> FindMany(string selector)
        {
            return _element.FindElements(SelectorParser.Parse(selector)).Select(e => (IElement)new SeleniumElement(e)).ToList();
        }

        public string? GetAttribute(string attributeName)
        {
            return _element.GetAttribute(attributeName);
        }

        public string? GetScopeHTML()
        {
            return _element.GetAttribute("outerHTML");
        }

        public string? GetText()
        {
            return _element.Text.Count() > 0 ? _element.Text : _element.GetAttribute("textContent");
        }

        public bool IsClickable()
        {
            throw new NotImplementedException();
        }

        public bool IsDisabled()
        {
            throw new NotImplementedException();
        }

        public bool IsEnabled()
        {
            return _element.Enabled;
        }

        public bool IsExist()
        {
            return false;
        }

        public bool IsVisible()
        {
            return _element.Displayed;
        }

        public void SendKeys(string text)
        {
            throw new NotImplementedException();
        }

        public void Type(string text)
        {
            _element.SendKeys(text);
        }
    }
}
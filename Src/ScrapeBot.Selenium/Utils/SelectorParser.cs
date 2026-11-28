using OpenQA.Selenium;

namespace ScrapeBot.Selenium
{
    public class SelectorParser
    {
        public static By Parse(string selector)
        {
            if (selector.StartsWith("xpath="))  return By.XPath(selector[6..]);
            if (selector.StartsWith("css="))    return By.CssSelector(selector[4..]);
            if (selector.StartsWith("id="))     return By.Id(selector[3..]);
            if (selector.StartsWith("text="))   return By.XPath($"//*[text()='{selector[5..]}']");
            if(selector.StartsWith("name="))    return By.TagName(selector[5..]);
            return By.CssSelector(selector);    // default
        }
    }
}
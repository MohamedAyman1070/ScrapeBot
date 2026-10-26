namespace ScrapeBot.Core
{
    public interface IElement
    {
        string GetText();
        string GetAttribute(string attributeName);
        void Click();
        void Type(string text);
        void SendKeys(string text);
        string GetScopeHTML();

        // searching for child elements
        IElement Find(string selector);
        IEnumerable<IElement> FindMany(string selector);
    }
}
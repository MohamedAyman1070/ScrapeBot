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
        bool IsVisible();
        bool IsExist();
        bool IsClickable();
        bool ContainText(string text);
        bool IsEnabled();
        bool IsDisabled();
        

        // searching for child elements
        IElement Find(string selector);
        IEnumerable<IElement> FindMany(string selector);

        public IElement WaitForElement(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3);
        
    }
}
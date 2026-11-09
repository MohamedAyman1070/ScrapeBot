namespace ScrapeBot.Core
{
    public interface IElement
    {
        IReadOnlyList<PathNode> path { get; }
        string Name {get; set;}
        string? GetText();
        string? GetAttribute(string attributeName);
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
        IElement Find(string selector, string? name = null);
        IElement? TryFind(string selector, string? name = null);
        IEnumerable<IElement> FindMany(string selector, string? name = null);
        
    }
}
namespace ScrapeBot.Core
{
    public interface IElement
    {
        IReadOnlyList<PathNode> path { get; }
        string Name {get; set;}
        string Selector {get; set;}
        string? GetText();
        string? GetAttribute(string attributeName);
        void Click();
        void Type(string text);
        void SendKeys(string text);
        ///<summary>Get parent HTML component as a string</summary> 
        string GetScopeHTML();
        /// <summary>Get the HTML content of the component as a string</summary>
        string GetInnerHTML();
        string GetTagName();
        bool IsVisible();
        bool IsExist();
        bool IsClickable();
        bool ContainText(string text);
        bool IsEnabled();
        bool IsDisabled();
        

        // searching for child elements
        Task<IElement> FindAsync(string selector, string? name = null);
        Task<IElement?> TryFindAsync(string selector, string? name = null);
        Task<IEnumerable<IElement>> FindManyAsync(string selector, string? name = null);
        
    }
}
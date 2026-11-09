namespace ScrapeBot.Core.models
{
    // for error detection
    public class ElementSnapshot
    {
        public string Selector { get; set; }
        public string? InnerHtml { get; set; }
        public string Name {get; set;}
        public string? TagName {get; set;}
        public ElementSnapshot(string selector,
          string innerHtml,
           string name, string tagName)
        {
            Selector = selector;
            InnerHtml = innerHtml;
            Name = name;
            TagName = tagName;
        }
    }
}
namespace ScrapeBot.Core.models
{
    // for error detection
    public class ElementSnapshot
    {
        public string Selector { get; set; }
        public string? InnerHtml { get; set; }
        public string Name {get; set;}
        public string? TagName {get; set;}
        public ElementSnapshot(IElement element)
        {
            Selector = element?.Selector ?? string.Empty;
            InnerHtml = element?.GetInnerHTML() ?? string.Empty;
            Name = element?.Name ?? "Element";
            TagName = element?.GetTagName() ?? string.Empty;
        }
        public override string ToString()
        {
            return $"Element{{ Name: {Name}, TagName: {TagName}, Selector: {Selector} }}";
        }
    }
}
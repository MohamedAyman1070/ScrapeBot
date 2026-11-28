namespace ScrapeBot.Core.models
{
    // for error detection
    public class ElementSnapshot
    {
        public string Selector { get; set; }
        public string? InnerHtml { get; set; }
        public string Name { get; set; }
        public string? TagName { get; set; }
        public ElementSnapshot(IElement element)
        {
            Selector = element?.Selector ?? string.Empty;
            InnerHtml = GetInnerHTML(element);
            Name = element?.Name ?? "Element";
            TagName = GetTagName(element);
        }
        public override string ToString()
        {
            return $"Element{{ Name: {Name}, TagName: {TagName}, Selector: {Selector} }}";
        }
        private string? GetInnerHTML(IElement? element)
        {
            return element is null
                ? string.Empty
                : element.GetInnerHTMLAsync().GetAwaiter().GetResult();
        }
        private string? GetTagName(IElement? element)
        {
            return element is null
               ? string.Empty
               : element.GetTagNameAsync().GetAwaiter().GetResult();
        }
    }
}
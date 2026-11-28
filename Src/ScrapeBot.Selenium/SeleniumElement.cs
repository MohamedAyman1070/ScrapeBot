using OpenQA.Selenium;
using ScrapeBot.Core;
using ScrapeBot.Core.exceptions;
using ScrapeBot.Core.models;

namespace ScrapeBot.Selenium
{
    public class SeleniumElement : IElement
    {
        private readonly IWebElement _element;
        public SeleniumElement(IWebElement element, IReadOnlyList<PathNode>? path = null)
        {
            _element = element;
            Path = path ?? Array.Empty<PathNode>();
        }

        public IReadOnlyList<PathNode> Path { get; }

        public string Name { get; set; } = string.Empty;
        public string Selector { get; set; } = string.Empty;

        public Task<string?> GetTextAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(GetText());
        }
        public Task<string?> GetAttributeAsync(string attributeName, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(GetAttribute(attributeName));
        }
        public Task ClickAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            Click();
            return Task.CompletedTask;
        }
        public Task TypeAsync(string text, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            Type(text);
            return Task.CompletedTask;
        }
        public Task SendKeysAsync(string text, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            SendKeys(text);
            return Task.CompletedTask;
        }

        public Task<string> GetOuterHTMLAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(GetScopeHTML() ?? string.Empty);
        }

        public Task<string> GetInnerHTMLAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(GetInnerHTML());
        }

        public Task<string> GetTagNameAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(GetTagName());
        }

        public Task<bool> IsVisibleAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(IsVisible());
        }

        public Task<bool> IsClickableAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(IsClickable());
        }

        public Task<bool> IsEnabledAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(IsEnabled());
        }

        public Task<bool> ContainsTextAsync(string text, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(ContainText(text));
        }

        public Task<IElement> FindAsync(string selector, string? name = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(Find(selector, name));
        }

        public Task<IElement?> TryFindAsync(string selector, string? name = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(TryFind(selector, name));
        }

        public Task<IReadOnlyList<IElement>> FindManyAsync(string selector, string? name = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<IElement>>(FindMany(selector, name).ToArray());
        }

        internal void Click()
        {
            _element.Click();
        }

        internal bool ContainText(string text)
        {
            return GetText()?.Contains(text) == true;
        }

        internal IElement Find(string selector, string? name = null)
        {
            Name = name ?? "Element";
            Selector = selector;
            PathNode node = PathNode.CreateFound(this);
            var attemptForNewPath = Path.Append(node).ToList();
            try
            {
                var nestedElement = new SeleniumElement(_element.FindElement(SelectorParser.Parse(selector)), attemptForNewPath);
                return nestedElement;
            }
            catch (NoSuchElementException ex)
            {
                attemptForNewPath[^1] = PathNode.CreateNotFound(this);
                throw new ElementNotFoundException(attemptForNewPath);
            }
        }

        internal IEnumerable<IElement> FindMany(string selector, string? name = null)
        {
            Name = name ?? "List";
            Selector = selector;
            var newListPath = Path.Append(PathNode.CreateList(this)).ToList();

            var elements = _element.FindElements(SelectorParser.Parse(selector))
                .Select((element, index) =>
                {
                    //instead of creating two elements, make the Path mutable 
                    var elementForSnapshot = new SeleniumElement(element, newListPath);
                    elementForSnapshot.Name = name is null ? $"Element {index}" : $"{name}_{index}";
                    var elementNode = PathNode.CreateFound(elementForSnapshot, index);

                    return (IElement)new SeleniumElement(
                        element,
                        newListPath.Append(elementNode).ToList());
                })
                .ToList();
            if (elements.Count == 0)
            {
                newListPath[^1] = PathNode.CreateNotFound(this);
            }
            return elements;
        }
        internal IElement? TryFind(string selector, string? name = null)
        {
            try
            {
                return Find(selector, name);
            }
            catch (ElementNotFoundException)
            {
                return null;
            }
        }

        internal string? GetAttribute(string attributeName)
        {
            return _element?.GetAttribute(attributeName) ?? string.Empty;
        }

        internal string GetInnerHTML()
        {
            return _element?.GetAttribute("innerHTML") ?? string.Empty;
        }

        internal string? GetScopeHTML()
        {
            return _element?.GetAttribute("outerHTML") ?? string.Empty;
        }

        internal string GetTagName()
        {
            return _element?.TagName ?? string.Empty;
        }

        internal string? GetText()
        {
            return _element?.Text.Count() > 0 ? _element.Text : _element?.GetAttribute("textContent");
        }

        internal bool IsClickable()
        {
            return _element.Displayed && _element.Enabled;
        }

        internal bool IsDisabled()
        {
            throw new NotImplementedException();
        }

        internal bool IsEnabled()
        {
            return _element.Enabled;
        }

        internal bool IsExist()
        {
            return false;
        }

        internal bool IsVisible()
        {
            return _element.Displayed;
        }

        internal void SendKeys(string text)
        {
            _element.SendKeys(text);
        }


        internal void Type(string text)
        {
            _element.SendKeys(text);
        }
    }
}
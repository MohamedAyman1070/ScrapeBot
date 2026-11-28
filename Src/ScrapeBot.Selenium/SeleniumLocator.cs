using OpenQA.Selenium;
using ScrapeBot.Core;
using ScrapeBot.Core.exceptions;
using ScrapeBot.Core.models;

namespace ScrapeBot.Selenium
{
    public class SeleniumLocator : ILocator
    {
        private SeleniumBrowserDriver _browserDriver;

        public SeleniumLocator(SeleniumBrowserDriver browserDriver)
        {
            _browserDriver = browserDriver;
        }

        public Task<IElement> FindAsync(string selector, string? name = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Find(selector, name));
        }
        public Task<IReadOnlyList<IElement>> FindManyAsync(string selector, string? name = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<IElement>>(FindMany(selector, name).ToArray());
        }
        public Task<IElement?> TryFindAsync(string selector, string? name = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(TryFind(selector, name));
        }
        internal IElement Find(string selector, string? name = null)
        {
            PathNode pathNode = GetDummyPathNode(name, selector, NodeType.NotFound);
            try
            {
                var element = _browserDriver.GetDriver().FindElement(SelectorParser.Parse(selector));
                var seleniumElement = new SeleniumElement(element, [pathNode])
                {
                    Name = name ?? string.Empty,
                    Selector = selector
                };
                pathNode = PathNode.CreateFound(seleniumElement);
                return seleniumElement;
            }
            catch (NoSuchElementException)
            {
                throw new ElementNotFoundException(new SeleniumElement(null, [pathNode]).Path);
            }
        }

        private PathNode GetDummyPathNode(string? name, string selector, NodeType nodeType = NodeType.Element)
        {
            var dummyElement = new SeleniumElement(null)
            {
                Name = name ?? string.Empty,
                Selector = selector
            };
            return new PathNode(new ElementSnapshot(dummyElement), nodeType);
        }

        internal IEnumerable<IElement> FindMany(string selector, string? name = null)
        {
            //listNode is never used , 
            PathNode listNode = GetDummyPathNode(name, selector, NodeType.List);
            var elements = _browserDriver.GetDriver()
            .FindElements(SelectorParser.Parse(selector))
            .Select((e, index) =>
            {

                var dummyElement = new SeleniumElement(e, [listNode])
                {
                    Name = name is null ? $"Element {index}" : $"{name}_{index}",
                    Selector = selector
                };

                PathNode pathNode = PathNode.CreateFound(dummyElement, index);

                var innerElement = new SeleniumElement(e, [listNode, pathNode])
                {
                    Name = name is null ? $"Element {index}" : $"{name}_{index}",
                    Selector = selector
                };


                return (IElement)innerElement;
            })
            .ToList();
            if (elements.Count == 0)
            {
                var NotFoundList = new SeleniumElement(null, [listNode])
                {
                    Name = name ?? string.Empty,
                    Selector = selector
                };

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
    }
}
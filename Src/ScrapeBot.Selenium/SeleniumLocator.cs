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
        public IElement Find(string selector, string? name = null)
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
            }catch(NoSuchElementException)
            {
                throw new ElementNotFoundException(new SeleniumElement(null, [pathNode]).path);
            }
        }

        private PathNode GetDummyPathNode(string? name, string selector , NodeType nodeType = NodeType.Element)
        {
            var dummyElement = new SeleniumElement(null)
            {
                Name = name,
                Selector = selector
            };
            return new PathNode(new ElementSnapshot(dummyElement),nodeType);
        }

        public IEnumerable<IElement> FindMany(string selector, string? name = null)
        {
            PathNode listNode = GetDummyPathNode(name, selector, NodeType.List);
            var elements = _browserDriver.GetDriver()
            .FindElements(SelectorParser.Parse(selector))
            .Select((e, index) => {
                
                var dummyElement = new SeleniumElement(e, [listNode])
                {
                    Name = name+"_"+index??$"Element {index}",
                    Selector = selector
                };

                PathNode pathNode = PathNode.CreateFound(dummyElement , index);
                
                var innerElement = new SeleniumElement(e, [listNode, pathNode])
                {
                    Name = name+"_"+index??$"Element {index}",
                    Selector = selector
                };
                
                
                return (IElement)innerElement;
                })
            .ToList();
            if(elements.Count == 0)
            {
                var NotFoundList = new SeleniumElement(null, [listNode])
                {
                    Name = name,
                    Selector = selector
                };
                throw new ElementNotFoundException(NotFoundList.path);
            }
            return elements;
        }

        public IElement? TryFind(string selector, string? name = null)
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
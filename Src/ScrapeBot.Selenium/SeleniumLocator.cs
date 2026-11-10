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
                pathNode = new PathNode(new ElementSnapshot(new SeleniumElement(element, [pathNode])), NodeType.Element);
                return new SeleniumElement(element,[pathNode]);   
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
                
                ElementSnapshot snapshot = new ElementSnapshot(new SeleniumElement(e, [listNode]))
                {
                    Name = name+"_"+index??$"Element {index}",
                    Selector = selector
                };

                PathNode pathNode = new PathNode(snapshot, NodeType.Element, index);
                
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
                listNode = new PathNode(new ElementSnapshot(new SeleniumElement(null, [listNode])), NodeType.NotFound);
                throw new ElementNotFoundException(new SeleniumElement(null, [listNode]).path);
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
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
            this.path = path ?? Array.Empty<PathNode>();
        }

        public IReadOnlyList<PathNode> path {get; }

        public string Name {get; set;}
        public string Selector {get; set; }

        public void Click()
        {
            _element.Click();
        }

        public bool ContainText(string text)
        {
            throw new NotImplementedException();
        }

        public IElement Find(string selector, string? name = null)
        {
            Name = name??"Element";
            Selector = selector;
            PathNode node = new PathNode(new ElementSnapshot(this), NodeType.Element);
            var attemptForNewPath = path.Append(node).ToList();
            try
            {
               var nestedElement = new SeleniumElement(_element.FindElement(SelectorParser.Parse(selector)), attemptForNewPath);
               return nestedElement;
            }catch (NoSuchElementException ex)
            {
                attemptForNewPath[^1] = new PathNode(new ElementSnapshot(this), NodeType.NotFound);
                throw new ElementNotFoundException(attemptForNewPath);
            }
        }

        public IEnumerable<IElement> FindMany(string selector, string? name = null)
        {
            Name = name??"List";
            Selector = selector;
            var newListPath = path.Append(new PathNode(new ElementSnapshot(this), NodeType.List)).ToList();

            var elements = _element.FindElements(SelectorParser.Parse(selector))
                .Select((element, index) =>
                {
                    var elementForSnapshot = new SeleniumElement(element, newListPath);
                    elementForSnapshot.Name = name+"_"+index??$"Element {index}";
                    var elementNode = new PathNode(
                        new ElementSnapshot(elementForSnapshot),
                        NodeType.Element,
                        listIndex: index);

                    return (IElement)new SeleniumElement(
                        element,
                        newListPath.Append(elementNode).ToList());
                })
                .ToList();
            if (elements.Count == 0)
            {
                newListPath[^1] = new PathNode(new ElementSnapshot(this), NodeType.NotFound);
                throw new ElementNotFoundException(newListPath);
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

        public string? GetAttribute(string attributeName)
        {
            return _element.GetAttribute(attributeName);
        }

        public string GetInnerHTML()
        {
            return _element.GetAttribute("innerHTML")!;
        }

        public string? GetScopeHTML()
        {
            return _element.GetAttribute("outerHTML");
        }

        public string GetTagName()
        {
            return _element.TagName;
        }

        public string? GetText()
        {
            return _element.Text.Count() > 0 ? _element.Text : _element.GetAttribute("textContent");
        }

        public bool IsClickable()
        {
            throw new NotImplementedException();
        }

        public bool IsDisabled()
        {
            throw new NotImplementedException();
        }

        public bool IsEnabled()
        {
            return _element.Enabled;
        }

        public bool IsExist()
        {
            return false;
        }

        public bool IsVisible()
        {
            return _element.Displayed;
        }

        public void SendKeys(string text)
        {
            throw new NotImplementedException();
        }


        public void Type(string text)
        {
            _element.SendKeys(text);
        }
    }
}
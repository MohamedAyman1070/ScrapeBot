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
            return GetText()!.Contains(text);
        }

        public IElement Find(string selector, string? name = null)
        {
            Name = name??"Element";
            Selector = selector;
            PathNode node = PathNode.CreateFound(this);
            var attemptForNewPath = path.Append(node).ToList();
            try
            {
               var nestedElement = new SeleniumElement(_element.FindElement(SelectorParser.Parse(selector)), attemptForNewPath);
               return nestedElement;
            }catch (NoSuchElementException ex)
            {
                attemptForNewPath[^1] = PathNode.CreateNotFound(this);
                throw new ElementNotFoundException(attemptForNewPath);
            }
        }

        public IEnumerable<IElement> FindMany(string selector, string? name = null)
        {
            Name = name??"List";
            Selector = selector;
            var newListPath = path.Append(PathNode.CreateList(this)).ToList();

            var elements = _element.FindElements(SelectorParser.Parse(selector))
                .Select((element, index) =>
                {
                    var elementForSnapshot = new SeleniumElement(element, newListPath);
                    elementForSnapshot.Name = name+"_"+index??$"Element {index}";
                    var elementNode = PathNode.CreateFound(elementForSnapshot, index);

                    return (IElement)new SeleniumElement(
                        element,
                        newListPath.Append(elementNode).ToList());
                })
                .ToList();
            if (elements.Count == 0)
            {
                newListPath[^1] = PathNode.CreateNotFound(this);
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
            return _element?.GetAttribute(attributeName) ?? string.Empty;
        }

        public string GetInnerHTML()
        {
            return _element?.GetAttribute("innerHTML") ?? string.Empty;
        }

        public string? GetScopeHTML()
        {
            return _element?.GetAttribute("outerHTML") ?? string.Empty;
        }

        public string GetTagName()
        {
            return _element?.TagName ?? string.Empty;
        }

        public string? GetText()
        {
            return _element?.Text.Count() > 0 ? _element.Text : _element?.GetAttribute("textContent");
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
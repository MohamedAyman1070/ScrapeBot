using ScrapeBot.Core.models;

namespace ScrapeBot.Core.exceptions
{
    public class ElementNotFoundException : Exception
    {
        public ElementNotFoundException(IReadOnlyList<PathNode> path) :base (

            message: $"Element not found at path: {string.Join(" > ", path.Select(n => n.ToString()))}"
        )
        {
        }
    }
};
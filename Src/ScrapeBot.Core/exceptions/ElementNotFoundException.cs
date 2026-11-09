using ScrapeBot.Core.models;

namespace ScrapeBot.Core.exceptions
{
    public class ElementNotFoundException : Exception
    {
        public ElementNotFoundException(string Path) :base (

            message: $"Element not found at path: {Path}"
        )
        {
        }
    }
};
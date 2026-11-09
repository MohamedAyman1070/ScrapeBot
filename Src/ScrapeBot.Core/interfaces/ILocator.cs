namespace ScrapeBot.Core
{
    public interface ILocator
    {

        IElement Find(string selector, string? name = null);
        IEnumerable<IElement> FindMany(string selector);
        IElement? TryFind(string selector, string? name = null);
    }
}
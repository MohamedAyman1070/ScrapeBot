namespace ScrapeBot.Core
{
    public interface ILocator
    {

        IElement Find(string selector, string? name = null);
        IEnumerable<IElement> FindMany(string selector , string? name = null);
        IElement? TryFind(string selector, string? name = null);
    }
}
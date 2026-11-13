namespace ScrapeBot.Core
{
    public interface ILocator
    {

        Task<IElement> FindAsync(string selector, string? name = null);
        Task<IEnumerable<IElement>> FindManyAsync(string selector, string? name = null);
        Task<IElement?> TryFindAsync(string selector, string? name = null);
    }
}
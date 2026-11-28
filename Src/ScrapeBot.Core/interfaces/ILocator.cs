namespace ScrapeBot.Core
{
    public interface ILocator
    {
        Task<IElement> FindAsync(string selector, string? name = null, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<IElement>> FindManyAsync(string selector, string? name = null, CancellationToken cancellationToken = default);
        Task<IElement?> TryFindAsync(string selector, string? name = null, CancellationToken cancellationToken = default);
    }
}
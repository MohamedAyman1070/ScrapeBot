using ScrapeBot.Core;

public interface IElement
{
    // data (sync)
    IReadOnlyList<PathNode> Path { get; }
    string Name { get; }
    string Selector { get; }

    // I/O (async)
    Task<string?> GetTextAsync(CancellationToken ct = default);
    Task<string?> GetAttributeAsync(string attributeName, CancellationToken ct = default);
    Task ClickAsync(CancellationToken ct = default);
    Task TypeAsync(string text, CancellationToken ct = default);
    Task SendKeysAsync(string text, CancellationToken ct = default);

    Task<string> GetOuterHTMLAsync(CancellationToken ct = default);
    Task<string> GetInnerHTMLAsync(CancellationToken ct = default);
    Task<string> GetTagNameAsync(CancellationToken ct = default);

    Task<bool> IsVisibleAsync(CancellationToken ct = default);
    Task<bool> IsClickableAsync(CancellationToken ct = default);
    Task<bool> IsEnabledAsync(CancellationToken ct = default);
    Task<bool> ContainsTextAsync(string text, CancellationToken ct = default);

    // child lookup (async)
    Task<IElement> FindAsync(string selector, string? name = null, CancellationToken ct = default);
    Task<IElement?> TryFindAsync(string selector, string? name = null, CancellationToken ct = default);
    Task<IReadOnlyList<IElement>> FindManyAsync(string selector, string? name = null, CancellationToken ct = default);
}
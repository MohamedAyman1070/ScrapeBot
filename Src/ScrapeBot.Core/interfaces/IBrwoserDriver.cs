namespace ScrapeBot.Core
{
    public interface IBrowserDriver
    {
        Task OpenAsync(CancellationToken cancellationToken = default);
        Task CloseAsync(CancellationToken cancellationToken = default);
        Task NavigateAsync(string url, CancellationToken cancellationToken = default);

        Task BackAsync(CancellationToken cancellationToken = default);

        Task QuitAsync(CancellationToken cancellationToken = default);
        Task ForwardAsync(CancellationToken cancellationToken = default);

        Task<string> GetCurrentUrlAsync(CancellationToken cancellationToken = default);

        Task<string> GetWindowTitleAsync(CancellationToken cancellationToken = default);

        Task RefreshAsync(CancellationToken cancellationToken = default);

        Task<byte[]> TakeScreenshotAsync(CancellationToken cancellationToken = default);

        Task<string> GetPageSourceAsync(CancellationToken cancellationToken = default);
        Task ExecuteScript(string script);
    }
}
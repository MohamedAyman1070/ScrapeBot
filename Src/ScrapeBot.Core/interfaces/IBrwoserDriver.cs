namespace ScrapeBot.Core
{
    public interface IBrowserDriver
    {
        Task OpenAsync();
        Task CloseAsync();
        Task NavigateAsync(string url);

        Task BackAsync();

        Task QuitAsync();
        Task ForwardAsync();

        Task<string> GetCurrentUrlAsync();

        Task<string> GetWindowTitleAsync();

        Task RefreshAsync();
        
        Task<byte[]> TakeScreenshotAsync();

        Task<string> GetPageSourceAsync();

    }
}
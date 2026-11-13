namespace ScrapeBot.Core
{
    public interface IRetryEngine
    {
        Task RetryAsync(Func<Task> func, int attempts = 3, Action? onFailure = null, int delayMs = 500);
        Task<T> RetryAsync<T>(Func<Task<T>> func, int attempts = 3, Action? onFailure = null, int delayMs = 500);
    }
}
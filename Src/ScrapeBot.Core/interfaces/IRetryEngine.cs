namespace ScrapeBot.Core
{
    public interface IRetryEngine
    {
        Task RetryAsync(Func<Task> func, int attempts = 3, Func<Exception, Task>? onFailure = null, int delayMs = 500, CancellationToken cancellationToken = default);
        Task<T> RetryAsync<T>(Func<Task<T>> func, int attempts = 3, Func<Exception, Task>? onFailure = null, int delayMs = 500, CancellationToken cancellationToken = default);
    }
}
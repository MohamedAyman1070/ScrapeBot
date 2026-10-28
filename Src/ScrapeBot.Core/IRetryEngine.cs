namespace ScrapeBot.Core
{
    public interface IRetryEngine
    {
        Task Retry(Func<Task> func, int attempts = 3, Action? OnFailure = null,int delayMs=500);
        Task<T> Retry<T>(Func<Task<T>> func, int attempts = 3, Action? OnFailure = null,int delayMs=500);
    }
}
namespace ScrapBot.Core
{
    public interface IRetryEngine
    {
        void Retry(Action func, int attempts = 3, Action? OnFailure = null);
        T Retry<T>(Func<T> func, int attempts = 3, Action? OnFailure = null);
    }
}
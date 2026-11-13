
namespace ScrapeBot.Core
{
    public class RetryEngine : IRetryEngine
    {
        public async Task<T> RetryAsync<T>(Func<Task<T>> func, int attempts = 3, Action? onFailure = null, int delayMs = 500)
        {
        ArgumentNullException.ThrowIfNull(func);
        ValidateRetryOptions(attempts, delayMs);

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await func();
            }
            catch when (attempt < attempts)
            {
                await Task.Delay(delayMs);
            }
            catch
            {
                onFailure?.Invoke();
                throw;
            }
        }
        }

        public async Task RetryAsync(Func<Task> func, int attempts = 3, Action? onFailure = null, int delayMs = 500)
        {
        ArgumentNullException.ThrowIfNull(func);
        ValidateRetryOptions(attempts, delayMs);

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await func();
                return;
            }
            catch when (attempt < attempts)
            {
                await Task.Delay(delayMs);
            }
            catch
            {
                onFailure?.Invoke();
                throw;
            }
        }
        }

        private static void ValidateRetryOptions(int attempts, int delayMs)
        {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attempts);
        ArgumentOutOfRangeException.ThrowIfNegative(delayMs);
        }
    }
}

namespace ScrapeBot.Core
{
    public class RetryEngine : IRetryEngine
    {
        public async Task<T> RetryAsync<T>(Func<Task<T>> func, int attempts = 3, Func<Exception, Task>? onFailure = null, int delayMs = 500, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(func);
            ValidateRetryOptions(attempts, delayMs);

            for (var attempt = 1; ; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    return await func();
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch when (attempt < attempts)
                {
                    await Task.Delay(delayMs, cancellationToken);
                }
                catch (Exception exception)
                {
                    if (onFailure is not null)
                    {
                        await onFailure(exception);
                    }

                    throw;
                }
            }
        }

        public async Task RetryAsync(Func<Task> func, int attempts = 3, Func<Exception, Task>? onFailure = null, int delayMs = 500, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(func);
            ValidateRetryOptions(attempts, delayMs);

            for (var attempt = 1; ; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    await func();
                    return;
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch when (attempt < attempts)
                {
                    await Task.Delay(delayMs, cancellationToken);
                }
                catch (Exception exception)
                {
                    if (onFailure is not null)
                    {
                        await onFailure(exception);
                    }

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
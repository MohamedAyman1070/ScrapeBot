
namespace ScrapeBot.Core
{
        public class RetryEngine : IRetryEngine
    {
        public async Task<T> Retry<T>(Func<Task<T>> func, int attempts = 3, Action? OnFailure = null,int delayMs =500)
        {
             for (int i = 0; i < attempts; i++)
            {
                try {
                    return await func(); 
                 }
                catch (Exception ex)
                {
                    if (i < attempts - 1) await Task.Delay(delayMs);
                }
            }

            if (OnFailure is not null)  OnFailure();
            throw new Exception("retry exhusted");
        }

        public async Task Retry(Func<Task> func, int attempts = 3, Action? OnFailure = null,int delayMs=500)
        {
            for (int i = 0; i < attempts; i++)
            {
                try {  await func(); return; }
                catch (Exception ex)
                {
                    if (i < attempts - 1) await Task.Delay(delayMs);
                }
            }

            if (OnFailure is not null)  OnFailure();
            throw new Exception("retry exhusted");
        }
    }
}
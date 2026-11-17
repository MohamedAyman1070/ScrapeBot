namespace ScrapeBot.Core
{
    public interface IWaitEngine
    {

        Task<IElement> WaitForElementAsync(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3, CancellationToken cancellationToken = default);
        Task WaitForPageLoadAsync(int timeoutInSeconds = 3, CancellationToken cancellationToken = default);
        Task WaitForURLContainsAsync(string urlFragment, int timeoutInSeconds = 3, CancellationToken cancellationToken = default);
        // Task<T> WaitForAsync<T>(Func<Task<T>> func, int timeoutInSeconds = 3, CancellationToken cancellationToken = default);
    }
}
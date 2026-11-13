namespace ScrapeBot.Core{
    public interface IWaitEngine
    {
       
        Task<IElement> WaitForElementAsync(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3);
        Task WaitForPageLoadAsync(int timeoutInSeconds = 3);
        Task WaitForURLContainsAsync(string urlFragment, int timeoutInSeconds = 3);
        Task<T> WaitForAsync<T>(Func<Task<T>> func, int timeoutInSeconds = 3);
    }
}
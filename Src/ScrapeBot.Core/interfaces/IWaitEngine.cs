namespace ScrapeBot.Core{
    public interface IWaitEngine
    {
       
        public IElement WaitForElement(string selector, Condition condition = Condition.Visible, int timeoutInSeconds = 3);
        public void WaitForPageLoad(int timeoutInSeconds = 3);
        public void WaitForURLContains(string urlFragment, int timeoutInSeconds = 3);
        public T WaitFor<T>(Func<T> func, int timeoutInSeconds = 3);
    }
}
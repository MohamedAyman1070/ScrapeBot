using ScrapBot.Core;

namespace ScrapeBot.Core
{
    public interface IBrowserEngine
    {
        public IBrowserDriver GetDriver();
        public ILocator GetLocator();
        public IRetryEngine GetRetryEngine();
        public IWaitEngine GetWaitEngine();
    }
}
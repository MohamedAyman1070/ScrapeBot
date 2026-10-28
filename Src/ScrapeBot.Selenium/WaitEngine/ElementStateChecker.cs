using ScrapeBot.Core;

namespace ScrapeBot.Selenium.WaitEngine
{
    public static class ElementStateChecker
    {
        public static bool Check(IElement element,IWaitEngine.Condition condition)
        {
            return condition switch
                {
                    // IWaitEngine.Condition.Exists  => element.IsExist(),
                    IWaitEngine.Condition.Visible => element.IsVisible() ,
                    IWaitEngine.Condition.Enabled => element.IsEnabled(),
                    _ => false
                };
        }
    }
}
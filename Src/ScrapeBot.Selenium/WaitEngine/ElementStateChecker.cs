using ScrapeBot.Core;

namespace ScrapeBot.Selenium.WaitEngine
{
    public static class ElementStateChecker
    {
        public static bool Check(IElement element,Condition condition)
        {
            return condition switch
                {
                    // IWaitEngine.Condition.Exists  => element.IsExist(),
                    Condition.Visible => element.IsVisible() ,
                    Condition.Enabled => element.IsEnabled(),
                    _ => false
                };
        }
    }
}
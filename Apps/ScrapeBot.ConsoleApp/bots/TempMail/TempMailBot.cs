using System.Threading.Tasks;
using OpenQA.Selenium.DevTools.V151.CSS;
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.BrowserProvider.Providers;

namespace ScrapeBot.Apps.bots.TempMail
{
    public class TempMailBot
    {
        private readonly Bot bot;
        private readonly string URL = "https://temp-mail.org";

        public TempMailBot()
        {
            var chromeProvider = new ChromeProvider();
            chromeProvider.WithIncognito();
            bot = new Bot(new SeleniumEngine(chromeProvider));
        }
        public async Task OpenAsync()
        {
            await bot.StartAsync();
            await bot.NavigateAsync(URL);
        }

        private async Task<string?> GetTempMail()
        {
            var input = await bot.WaitForElementAsync("xpath=//input[@id='mail' and contains(@class,'emailbox') and not(contains(@class,'disabledText'))]", timeoutInSeconds: 20);
            string? mail = input is null ? string.Empty : await input.GetAttributeAsync("value");
            return mail;
        }

        public async Task run()
        {
            await OpenAsync();
            string? mail = await GetTempMail();
            Console.WriteLine("Here is the Temp Mail: " + mail);
        }
    }
}
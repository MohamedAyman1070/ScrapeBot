using ScrapeBot.Apps.bots.Amazon.Models;
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.BrowserProvider.Providers;

namespace ScrapeBot.Apps.bots.Amazon
{
    public class AmazonBot
    {
        private const string AmazonUrl = "http://amazon.eg";
        private  IElement searchInput;
        private  IElement searchSubmitButton;
        private readonly AmazonCardSearcher cardSearcher;
        private string _product;
        private List<Card> cards;
        private readonly Bot bot;
        public AmazonBot()
        {
            var chromeProvider = new ChromeProvider();
            chromeProvider.WithIncognito();
            bot = new Bot(new SeleniumEngine(chromeProvider));
            bot.Start();
            bot.Navigate(AmazonUrl);
            bot.WaitForPageLoad();
            cardSearcher = new AmazonCardSearcher(bot);
        }

        public async Task Search(string product)
        {
            _product = product;
            searchInput = await bot.Retry(
                () => bot.WaitForElement(".nav-input.nav-progressive-attribute", timeoutInSeconds: 5)
            );
            searchSubmitButton = bot.Find("id=nav-search-submit-button");
            searchInput.Type(product);
            searchSubmitButton.Click();
        }

        public void GetCurrentProduct()
        {
            Console.WriteLine($"Current Product: {_product}");
        }

        public void CollectCards()
        {
            cards = cardSearcher.SearchCards();
        }

        public void Run()
        {
            CollectCards();
            foreach (var card in cards)
            {
                card.Print();
            }
        }
    }
}
using ScrapeBot.Apps.bots.Amazon.Models;
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.BrowserProvider.Providers;

namespace ScrapeBot.Apps.bots.Amazon
{
    public class AmazonBot
    {
        private const string AmazonUrl = "http://amazon.eg";
        private readonly AmazonCardSearcher cardSearcher;
        private string _product = string.Empty;
        private List<Card> cards = new();
        private readonly Bot bot;

        public AmazonBot()
        {
            var chromeProvider = new ChromeProvider();
            chromeProvider.WithIncognito();
            bot = new Bot(new SeleniumEngine(chromeProvider));
            cardSearcher = new AmazonCardSearcher(bot);
        }

        public async Task OpenAsync(CancellationToken cancellationToken = default)
        {
            await bot.StartAsync(cancellationToken);
            await bot.NavigateAsync(AmazonUrl, cancellationToken);
            await bot.WaitForPageLoadAsync(cancellationToken: cancellationToken);
        }

        public async Task SearchAsync(string product, CancellationToken cancellationToken = default)
        {
            _product = product;
            var searchInput = await bot.WaitForElementAsync(
                ".nav-input.nav-progressive-attribute",
                timeoutInSeconds: 5,
                cancellationToken: cancellationToken);
            var searchSubmitButton = await bot.FindAsync(
                "id=nav-search-submit-button",
                cancellationToken: cancellationToken);

            await searchInput.TypeAsync(product, cancellationToken);
            await searchSubmitButton.ClickAsync(cancellationToken);
        }

        public void GetCurrentProduct()
        {
            Console.WriteLine($"Current Product: {_product}");
        }

        public async Task CollectCardsAsync(CancellationToken cancellationToken = default)
        {
            cards = await cardSearcher.SearchCardsAsync(cancellationToken);
        }

        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            await CollectCardsAsync(cancellationToken);
            await bot.ExportJson(cards, "amazon_cards", cancellationToken);
            await bot.ExportToExcel(cards, "amazon_cards", cancellationToken);

            foreach (var card in cards)
            {
                card.Print();
            }
        }


        public Task StopAsync(CancellationToken cancellationToken = default) =>
            bot.QuitAsync(cancellationToken);
    }
}
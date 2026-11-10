using System.Globalization;
using ScrapeBot.Apps.bots.Amazon.Models;
using ScrapeBot.Apps.Writer;
using ScrapeBot.Core;

namespace ScrapeBot.Apps.bots.Amazon
{
    public class AmazonCardSearcher
    {
        private readonly Bot bot;

        public AmazonCardSearcher(Bot bot)
        {
            this.bot = bot;
        }

        public List<Card> SearchCards()
        {
            var containers = bot.FindAll(
                "xpath=//div[@data-component-type='s-search-result' and @data-index > 2]");
            
            var cards = new List<Card>();

            foreach (var container in containers)
            {
                cards.Add(ExtractCard(container));
            }

            return cards;
        }

        private Card ExtractCard(IElement container)
        {
            HtmlWriter.Write("CardContainer.html", container.GetScopeHTML());

            var card = new Card
            {
                Img = GetImg(container),
                ProductDescription = GetProductDescription(container),
                Review = GetReview(container),
                NumberOfRating = GetNumberOfRatings(container),
                PriceSymbol = GetPriceSymbol(container),
                Price = GetPrice(container),
                DeleveryDate = GetDeleveryDate(container),
                AddToCartBtn = GetAddToCartBtn(container)   ,
            };
            return card;
        }

        private string GetProductDescription(IElement container)
        {
            var descriptionContainer = container.Find("xpath=.//div[@data-cy='title-recipe']");
            return descriptionContainer.Find("name=h2").GetText();
        }
        private string GetReview(IElement container)
        {
            var reviewContainer = container.TryFind("xpath=.//div[@data-cy='reviews-block']");
            return reviewContainer?.Find("name=span").GetText() ?? string.Empty;
        }
        private int GetNumberOfRatings(IElement container)
        {
            var reviewContainer = container.TryFind("xpath=.//div[@data-cy='reviews-block']");
            var numberOfRatings = reviewContainer?.Find("xpath=.//a[contains(@aria-label, 'ratings')]").GetText();
            return numberOfRatings?.Length >= 3
                ? DefineNumberFromString(numberOfRatings.Trim('(', ')'))
                : -1;
        }
        private int DefineNumberFromString(string input)
        {
            input = input.Trim();
            var multiplier = 1m;

            if (input.EndsWith("K", StringComparison.OrdinalIgnoreCase))
            {
                multiplier = 1_000m;
                input = input[..^1];
            }
            else if (input.EndsWith("M", StringComparison.OrdinalIgnoreCase))
            {
                multiplier = 1_000_000m;
                input = input[..^1];
            }

            if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            {
                throw new FormatException($"'{input}' is not a valid rating count.");
            }

            return checked((int)(value * multiplier));
        }
        private string GetPriceSymbol(IElement container)
        {
            var priceContainer = container.TryFind("xpath=.//a[@aria-describedby='price-link']");
            return priceContainer?.Find("span.a-price-symbol").GetText() ?? string.Empty;
        }
        private string GetPrice(IElement container)
        {
            var priceContainer = container.TryFind("xpath=.//a[@aria-describedby='price-link']");
            return priceContainer?.Find("span.a-price-whole").GetText() ?? string.Empty;
        }
        private string GetDeleveryDate(IElement container)
        {
            var deliveryContainer = container.TryFind("xpath=.//div[@data-cy='delivery-block']");
            return deliveryContainer?.TryFind("id=WVCRIAFWG")?.GetText() ?? string.Empty;
        }
        private IElement? GetAddToCartBtn(IElement container)
        {
            var shippingContainer = container.TryFind(
                "xpath=.//div[@data-csa-c-content-id='s-search-add-to-cart-action']");
            return shippingContainer?.TryFind(
                ".puis-atcb-button input[name='submit.addToCart']") ;
        }
        private string GetImg(IElement container)
        {
            return bot.WaitFor<string>(() => container.Find("img.s-image").GetAttribute("src"), 10);
        }
    }
}

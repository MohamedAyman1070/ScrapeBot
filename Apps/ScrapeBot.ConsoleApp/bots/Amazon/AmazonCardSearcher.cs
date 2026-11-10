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
            const string resultsSelector =
                "xpath=//div[@data-component-type='s-search-result' and @data-index > 2]";

            bot.WaitForElement(resultsSelector, timeoutInSeconds: 10);
            var containers = bot.FindAll(resultsSelector, "Containers");
            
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
            return descriptionContainer?.Find("name=h2").GetText() ?? string.Empty;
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
                ? Bot.ParseAbbreviatedNumber(numberOfRatings.Trim('(', ')'))
                : -1;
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
            return bot.WaitFor<string>(() => container?.TryFind("img.s-image").GetAttribute("src"), 10) ?? string.Empty;
        }
    }
}

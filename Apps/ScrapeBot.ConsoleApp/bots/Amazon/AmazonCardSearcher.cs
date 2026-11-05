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
            var reviewContainer = container.Find("xpath=.//div[@data-cy='reviews-block']");
            return reviewContainer.Find("name=span").GetText();
        }
        private int GetNumberOfRatings(IElement container)
        {
            var reviewContainer = container.Find("xpath=.//div[@data-cy='reviews-block']");
            var numberOfRatings = reviewContainer
                .Find("xpath=.//a[contains(@aria-label, 'ratings')]")
                .GetText();
            return numberOfRatings.Length >= 3
                ? int.Parse(numberOfRatings.Trim('(', ')'))
                : -1;
        }
        private string GetPriceSymbol(IElement container)
        {
            var priceContainer = container.Find("xpath=.//a[@aria-describedby='price-link']");
            return priceContainer.Find("span.a-price-symbol").GetText();
        }
        private string GetPrice(IElement container)
        {
            var priceContainer = container.Find("xpath=.//a[@aria-describedby='price-link']");
            return priceContainer.Find("span.a-price-whole").GetText();
        }
        private string GetDeleveryDate(IElement container)
        {
            var deliveryContainer = container.Find("xpath=.//div[@data-cy='delivery-block']");
            return deliveryContainer.Find("id=WVCRIAFWG").GetText();
        }
        private IElement GetAddToCartBtn(IElement container)
        {
            var shippingContainer = container.Find(
                "xpath=.//div[@data-csa-c-content-id='s-search-add-to-cart-action']");
            return shippingContainer.Find(
                ".puis-atcb-button input[name='submit.addToCart']");
        }
        private string GetImg(IElement container)
        {
            return bot.WaitFor<string>(() => container.Find("img.s-image").GetAttribute("src"), 10);
        }
    }
}

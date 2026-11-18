using ScrapeBot.Apps.bots.Amazon.Models;
using ScrapeBot.Apps.Writer;
using ScrapeBot.Core;
using ScrapeBot.Core.Utils;

namespace ScrapeBot.Apps.bots.Amazon
{
    public class AmazonCardSearcher
    {
        private readonly Bot bot;

        public AmazonCardSearcher(Bot bot)
        {
            this.bot = bot;
        }

        public async Task<List<Card>> SearchCardsAsync(CancellationToken cancellationToken = default)
        {
            const string resultsSelector =
                "xpath=//div[@data-component-type='s-search-result' and @data-index > 2]";

            await bot.WaitForElementAsync(resultsSelector, timeoutInSeconds: 10, cancellationToken: cancellationToken);
            var containers = await bot.FindManyAsync(resultsSelector, "Containers", cancellationToken);
            var cards = new List<Card>(containers.Count);

            foreach (var container in containers)
            {
                cancellationToken.ThrowIfCancellationRequested();
                cards.Add(await ExtractCardAsync(container, cancellationToken));
            }

            return cards;
        }

        private async Task<Card> ExtractCardAsync(IElement container, CancellationToken cancellationToken)
        {
            var htmlScope = await container.GetOuterHTMLAsync(cancellationToken);
            await HtmlWriter.WriteAsync("CardContainer.html", htmlScope, cancellationToken);

            return new Card
            {
                Img = await GetImgAsync(container, cancellationToken),
                ProductDescription = await GetProductDescriptionAsync(container, cancellationToken),
                Review = await GetReviewAsync(container, cancellationToken),
                NumberOfRating = await GetNumberOfRatingsAsync(container, cancellationToken),
                PriceSymbol = await GetPriceSymbolAsync(container, cancellationToken),
                Price = await GetPriceAsync(container, cancellationToken),
                DeleveryDate = await GetDeleveryDateAsync(container, cancellationToken),
                AddToCartBtn = await GetAddToCartBtnAsync(container, cancellationToken),
            };
        }

        private Task<string> GetProductDescriptionAsync(IElement container, CancellationToken cancellationToken) =>
            GetNestedTextAsync(
                container,
                "xpath=.//div[@data-cy='title-recipe']",
                "name=h2",
                cancellationToken);

        private Task<string> GetReviewAsync(IElement container, CancellationToken cancellationToken) =>
            GetNestedTextAsync(
                container,
                "xpath=.//div[@data-cy='reviews-block']",
                "name=span",
                cancellationToken);

        private async Task<int> GetNumberOfRatingsAsync(IElement container, CancellationToken cancellationToken)
        {
            var numberOfRatings = await GetNestedTextAsync(
                container,
                "xpath=.//div[@data-cy='reviews-block']",
                "xpath=.//a[contains(@aria-label, 'ratings')]",
                cancellationToken);

            return numberOfRatings.Length >= 3
                ? NumberParser.ParseAbbreviatedNumber(numberOfRatings.Trim('(', ')'))
                : -1;
        }

        private Task<string> GetPriceSymbolAsync(IElement container, CancellationToken cancellationToken) =>
            GetNestedTextAsync(
                container,
                "xpath=.//a[@aria-describedby='price-link']",
                "span.a-price-symbol",
                cancellationToken);

        private Task<string> GetPriceAsync(IElement container, CancellationToken cancellationToken) =>
            GetNestedTextAsync(
                container,
                "xpath=.//a[@aria-describedby='price-link']",
                "span.a-price-whole",
                cancellationToken);

        private Task<string> GetDeleveryDateAsync(IElement container, CancellationToken cancellationToken) =>
            GetNestedTextAsync(
                container,
                "xpath=.//div[@data-cy='delivery-block']",
                "id=WVCRIAFWG",
                cancellationToken);

        private async Task<IElement?> GetAddToCartBtnAsync(IElement container, CancellationToken cancellationToken)
        {
            var shippingContainer = await container.TryFindAsync(
                "xpath=.//div[@data-csa-c-content-id='s-search-add-to-cart-action']",
                ct: cancellationToken);

            return shippingContainer is null
                ? null
                : await shippingContainer.TryFindAsync(
                    ".puis-atcb-button input[name='submit.addToCart']",
                    ct: cancellationToken);
        }

        private async Task<string> GetImgAsync(IElement container, CancellationToken cancellationToken)
        {
            var image = await container.TryFindAsync("img.s-image", ct: cancellationToken);
            if (image is null)
            {
                return string.Empty;
            }

            return await image.GetAttributeAsync("src", cancellationToken) ?? string.Empty;
        }

        private static async Task<string> GetNestedTextAsync(
            IElement container,
            string parentSelector,
            string childSelector,
            CancellationToken cancellationToken)
        {
            var parent = await container.TryFindAsync(parentSelector, ct: cancellationToken);
            if (parent is null)
            {
                return string.Empty;
            }

            var child = await parent.TryFindAsync(childSelector, ct: cancellationToken);
            if (child is null)
            {
                return string.Empty;
            }

            return await child.GetTextAsync(cancellationToken) ?? string.Empty;
        }
    }
}

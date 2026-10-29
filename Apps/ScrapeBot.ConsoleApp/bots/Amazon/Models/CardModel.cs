using ScrapeBot.Core;

namespace ScrapeBot.Apps.bots.Amazon.Models
{
    public class Card
    {
        public string? Img;
        public string? ProductDescription;
        public string? Review;
        public int?    NumberOfRating; 
        public string? Price; 
        public string? PriceSymbol ;
        public string? DeleveryDate;
        public IElement? AddToCartBtn;

    }
}
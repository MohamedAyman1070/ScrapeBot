using ScrapeBot.Core;

namespace ScrapeBot.Apps.bots.Amazon.Models
{
    public class Card
    {
        public string? Img { get; set; }
        public string? ProductDescription { get; set; }
        public string? Review { get; set; }
        public int? NumberOfRating { get; set; }
        public string? Price { get; set; }
        public string? PriceSymbol { get; set; }
        public string? DeleveryDate { get; set; }
        public IElement? AddToCartBtn;

        public void Print()
        {
            Console.WriteLine($"Image: {Img}");
            Console.WriteLine($"Product description: {ProductDescription}");
            Console.WriteLine($"Review: {Review}");
            Console.WriteLine($"Number of ratings: {NumberOfRating}");
            Console.WriteLine($"Price: {PriceSymbol} {Price}");
            Console.WriteLine($"Delivery date: {DeleveryDate}");
            Console.WriteLine();
        }
    }
}
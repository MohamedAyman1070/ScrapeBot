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
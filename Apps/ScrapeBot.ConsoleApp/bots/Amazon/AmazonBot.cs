using System.Numerics;
using ScrapeBot.Apps.bots.Amazon.Models;
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.BrowserProvider.Providers;

namespace ScrapeBot.Apps.bots.Amazon
{
    public class AmazonBot{
        private readonly string URL3 = "http://amazon.eg";
        private readonly Bot bot;
        private readonly IElement SearchInput, SearchSubmitBtn;
        private  List<IElement>? CardContainers;
        public AmazonBot()
        {
            ChromeProvider chromeProvider = new ChromeProvider();
            chromeProvider.WithIncognito();
            bot = new Bot(new SeleniumEngine(chromeProvider));
            bot.Start();
            bot.Navigate(URL3);
            bot.WaitForPageLoad();
            SearchInput = bot.WaitForElement(".nav-input.nav-progressive-attribute");
            SearchSubmitBtn = bot.Find("id=nav-search-submit-button");
        }
        public void Search(string product)
        {
            SearchInput.Type(product);
            SearchSubmitBtn.Click();
        }

        public List<Card> ExctractCards()
        {
            CardContainers = bot.FindAll(".sg-col-inner").ToList(); 
            List<Card> cards = new() ;
            foreach(IElement container in CardContainers)
            {
                // Console.WriteLine(container.GetScopeHTML());
                Card card = new Card();
                // card.Img = container.Find("img.s-image").GetAttribute("src");
                var innerContainer = container
                .Find(".a-section.a-spacing-small.puis-padding-left-small.puis-padding-right-small")
                .FindMany("name=div").ToList();
                card.ProductDescription = innerContainer[4].Find("name=span").GetText();
                card.Review = innerContainer[3].Find("name=span").GetText();
                string numOfRating= innerContainer[3].Find("a.a-link-normal").Find("name=span").GetText();
                card.NumberOfRating =int.Parse(numOfRating.Remove(0).Remove(numOfRating.Count()-1));
                card.PriceSymbol = innerContainer[2].Find("span.a-price-symbol").GetText();
                card.Price = innerContainer[2].Find("span.a-price-whole").GetText();
                card.DeleveryDate = innerContainer[1].Find("id=WVCRIAFWG").GetText();
                card.AddToCartBtn = innerContainer[0].Find(".puis-atcb-button input[name='submit.addToCart']");
                cards.Add(card);
            }
            return cards; 
        }

        public void Run()
        {
            // var div = bot.WaitForElement(".s-title-instructions-style");
            // var anchor = div.FindMany(".a-link-normal");
            // var span = anchor.First().Find("name=span");
            // Console.WriteLine("Text = " + span.GetText());
            var cards =  ExctractCards();
            foreach (var card in cards)
            {
                card.Print();
            }
        }
    }
}
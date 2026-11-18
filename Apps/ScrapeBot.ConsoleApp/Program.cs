using ScrapeBot.Apps.bots.Amazon;
using ScrapeBot.Apps.bots.TempMail;
using ScrapeBot.Core;
using ScrapeBot.Selenium;
using ScrapeBot.Selenium.BrowserProvider;
using ScrapeBot.Selenium.BrowserProvider.Providers;


ChromeProvider chromeProvider = new ChromeProvider();
chromeProvider.WithIncognito();

EdgeProvider edgeProvider = new EdgeProvider();
edgeProvider.WithIncognito();

FireFoxProvider fireFoxProvider = new FireFoxProvider();
fireFoxProvider.WithIncognito();

BraveProvider braveProvider = new BraveProvider();
braveProvider.WithIncognito();


IBrowserEngine engine = new SeleniumEngine(chromeProvider);

string URL1 = "http://google.com";
string URL2 = "http://youtube.com";
string URL3 = "http://amazon.eg";
string URL4 = "http://facebook.com";


// Bot bot = new Bot(engine);


// bot.Start();




// bot.Navigate(URL3);
// bot.WaitForPageLoad();
// System.Threading.Thread.Sleep(2000);
// bot.WaitForElement(".nav-input.nav-progressive-attribute").Type("laptop");
// bot.Find("id=nav-search-submit-button").Click();
// var div = bot.WaitForElement(".s-title-instructions-style");
// Console.WriteLine("print element = " + div.GetAttribute("outerHTML"));



// var anchor = div.FindMany(".a-link-normal");
// var span = anchor.First().Find("name=span");
// Console.WriteLine("Text = " + span.GetText());

// var h2 = anchor.Last().Find(".a-size-base-plus.a-spacing-none.a-color-base.a-text-normal");

// var span2 = h2.Find("name=span");

// Console.WriteLine("Text = " + span2.GetText());



// AmazonBot amazonBot = new AmazonBot();

// await amazonBot.CreateAsync();
// try
// {
//     await amazonBot.SearchAsync("laptops");
//     await amazonBot.RunAsync();
// }
// finally
// {
//     await amazonBot.StopAsync();
// }

TempMailBot tempMailBot = new TempMailBot();
await tempMailBot.run();
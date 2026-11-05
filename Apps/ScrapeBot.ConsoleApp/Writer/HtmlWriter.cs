using System.Reflection.Metadata;

namespace ScrapeBot.Apps.Writer
{
    public static class HtmlWriter
    {
        private static readonly string PATH = "bots/Amazon/HTML";
        public static void Write(string fileName,string HTML)
        {
            

            Directory.CreateDirectory(PATH);
            string fullPath = Path.Combine(PATH, fileName);
            File.WriteAllText(fullPath, HTML);
        }
    }
}
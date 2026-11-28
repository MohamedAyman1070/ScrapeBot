namespace ScrapeBot.Apps.Writer
{
    public static class HtmlWriter
    {
        private static readonly string PATH = "bots/Amazon/HTML";

        public static Task WriteAsync(
            string fileName,
            string html,
            CancellationToken cancellationToken = default)
        {
            Directory.CreateDirectory(PATH);
            string fullPath = Path.Combine(PATH, fileName);
            return File.WriteAllTextAsync(fullPath, html, cancellationToken);
        }
    }
}
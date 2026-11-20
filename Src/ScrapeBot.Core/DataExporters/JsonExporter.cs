using System.Text.Json;

namespace ScrapeBot.Core.DataExporters
{
    public class JsonExporter
    {
        private const string PATH = "/Exported Data";
        public async static Task Export<T>(IReadOnlyList<T> data, string fileName, string path, CancellationToken ct = default)
        {
            var list = data.ToList();

            Directory.CreateDirectory(PATH);
            var destination = Path.Combine(PATH, fileName);

            await using var fs = File.Create(destination);
            await JsonSerializer.SerializeAsync(fs, list, new JsonSerializerOptions
            {
                WriteIndented = true
            }, ct);
        }
    }
}
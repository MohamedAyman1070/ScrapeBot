using System.Text.Json;

namespace ScrapeBot.Core.DataExporters
{
    public class JsonExporter
    {
        public async static Task Export<T>(IReadOnlyList<T> data, string fileName, string path, CancellationToken ct = default)
        {
            var list = data.ToList();
            await using var fs = File.Create(path);
            await JsonSerializer.SerializeAsync(fs, list, new JsonSerializerOptions
            {
                WriteIndented = true
            }, ct);
        }
    }
}
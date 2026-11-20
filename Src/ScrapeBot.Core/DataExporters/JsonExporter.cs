using System.Text.Json;

namespace ScrapeBot.Core.DataExporters
{
    public class JsonExporter
    {
        private static readonly string ExportDirectory =
    Path.Combine(AppContext.BaseDirectory, "Exported Data");
        public async static Task Export<T>(IReadOnlyList<T> data, string fileName, CancellationToken ct = default)
        {
            var list = data.ToList();

            Console.WriteLine("list count : " + list.Count());

            Directory.CreateDirectory(ExportDirectory);
            var destination = Path.Combine(ExportDirectory, fileName + ".json");

            await using var fs = File.Create(destination);
            await JsonSerializer.SerializeAsync(fs, list, new JsonSerializerOptions
            {
                WriteIndented = true
            }, ct);
        }
    }
}
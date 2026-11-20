using System.Reflection.Metadata;
using System.Text.Json;
using ClosedXML.Excel;

namespace ScrapeBot.Core.DataExporters
{
    public class ExcelExporter
    {
        private static readonly string ExportDirectory =
    Path.Combine(AppContext.BaseDirectory, "Exported Data");
        public async static Task Export<T>(IReadOnlyList<T> data, string fileName, CancellationToken ct = default)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet(typeof(T).Name);

            //RIGHT COLS
            var props = typeof(T).GetProperties();
            for (int c = 0; c < props.Length; c++)
                ws.Cell(1, c + 1).Value = props[c].Name;

            //right rows
            int r = 2;
            foreach (var row in data)
            {
                ct.ThrowIfCancellationRequested();
                for (int c = 0; c < props.Length; c++)
                    ws.Cell(r, c + 1).Value = XLCellValue.FromObject(props[c].GetValue(row));
                r++;
            }

            Directory.CreateDirectory(ExportDirectory);
            var destination = Path.Combine(ExportDirectory, fileName + ".xlsx");
           
            wb.SaveAs(destination);
        }
    }
}
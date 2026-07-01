using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using System.IO;

namespace ZealEducationManager.Services
{
    public interface IExportService
    {
        Task<byte[]> ExportToPdfAsync(string title, List<Dictionary<string, object>> data, List<string> columns);
        Task<byte[]> ExportToExcelAsync(string sheetName, List<Dictionary<string, object>> data, List<string> columns);
    }

    public class ExportService : IExportService
    {
        public Task<byte[]> ExportToPdfAsync(string title, List<Dictionary<string, object>> data, List<string> columns)
        {
            return Task.Run(() =>
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    Document document = new Document();
                    PdfWriter.GetInstance(document, ms);
                    document.Open();

                    // Add title
                    document.Add(new Paragraph(title) { Alignment = Element.ALIGN_CENTER, Font = FontFactory.GetFont("Arial", 16, Font.BOLD) });
                    document.Add(new Paragraph(" "));

                    // Create table
                    PdfPTable table = new PdfPTable(columns.Count);
                    table.WidthPercentage = 100f;

                    // Add headers
                    foreach (var column in columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY
                        };
                        table.AddCell(cell);
                    }

                    // Add data rows
                    foreach (var row in data)
                    {
                        foreach (var column in columns)
                        {
                            var value = row.ContainsKey(column) ? row[column]?.ToString() ?? "" : "";
                            table.AddCell(new Phrase(value));
                        }
                    }

                    document.Add(table);
                    document.Close();

                    return ms.ToArray();
                }
            });
        }

        public Task<byte[]> ExportToExcelAsync(string sheetName, List<Dictionary<string, object>> data, List<string> columns)
        {
            return Task.Run(() =>
            {
                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add(sheetName);

                    // Add headers
                    for (int i = 0; i < columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = columns[i];
                        worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    // Add data rows
                    for (int i = 0; i < data.Count; i++)
                    {
                        for (int j = 0; j < columns.Count; j++)
                        {
                            var value = data[i].ContainsKey(columns[j]) ? data[i][columns[j]]?.ToString() ?? "" : "";
                            worksheet.Cells[i + 2, j + 1].Value = value;
                        }
                    }

                    // Auto-fit columns
                    for (int i = 1; i <= columns.Count; i++)
                    {
                        worksheet.Column(i).AutoFit();
                    }

                    return package.GetAsByteArray();
                }
            });
        }
    }
}
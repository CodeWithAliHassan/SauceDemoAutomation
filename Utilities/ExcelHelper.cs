using ClosedXML.Excel;

namespace SauceDemoAutomation.Utilities
{
    public static class ExcelHelper
    {
        public static List<Dictionary<string, string>> ReadExcelData(
            string filePath,
            string sheetName)
        {
            var data = new List<Dictionary<string, string>>();

            using var workbook = new XLWorkbook(filePath);

            var worksheet = workbook.Worksheet(sheetName);

            var firstRow = worksheet.FirstRowUsed();
            var lastRow = worksheet.LastRowUsed();

            if (firstRow == null || lastRow == null)
            {
                return data;
            }

            var headers = firstRow.CellsUsed()
                .Select(cell => cell.GetString().Trim())
                .ToList();

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var rowData = new Dictionary<string, string>();

                for (int i = 0; i < headers.Count; i++)
                {
                    rowData[headers[i]] =
                        row.Cell(i + 1).GetString().Trim();
                }

                data.Add(rowData);
            }

            return data;
        }
    }
}
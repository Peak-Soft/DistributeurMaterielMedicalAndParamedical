using ClosedXML.Excel;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;

namespace DentalManager.Infrastructure.Files;

public class ExcelService : IExcelService
{
    private readonly ILogger<ExcelService> _logger;

    public ExcelService(ILogger<ExcelService> logger) => _logger = logger;

    public Task<byte[]> ExportAsync<T>(IEnumerable<T> data, string sheetName = "Sheet1", CancellationToken ct = default)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(sheetName);

        var items = data.ToList();
        if (items.Count == 0)
        {
            _logger.LogWarning("ExportAsync: no data to export for type {Type}", typeof(T).Name);
            return Task.FromResult(Array.Empty<byte>());
        }

        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Write headers
        for (int col = 0; col < properties.Length; col++)
        {
            var cell = worksheet.Cell(1, col + 1);
            cell.Value = properties[col].Name;
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        }

        // Write data rows
        for (int row = 0; row < items.Count; row++)
        {
            var item = items[row];
            for (int col = 0; col < properties.Length; col++)
            {
                var value = properties[col].GetValue(item);
                var cell = worksheet.Cell(row + 2, col + 1);

                if (value == null)
                    cell.Value = string.Empty;
                else if (value is DateTime dt)
                    cell.Value = dt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                else if (value is decimal dec)
                    cell.Value = (double)dec;
                else if (value is bool b)
                    cell.Value = b ? "Oui" : "Non";
                else if (value is Enum en)
                    cell.Value = en.ToString();
                else
                    cell.Value = value.ToString() ?? string.Empty;
            }
        }

        worksheet.Columns().AdjustToContents();
        var stream = new MemoryStream();
        workbook.SaveAs(stream);
        _logger.LogInformation("Excel exported: {Count} rows, type {Type}", items.Count, typeof(T).Name);
        return Task.FromResult(stream.ToArray());
    }

    public Task<byte[]> ExportMultipleSheetsAsync(Dictionary<string, object> sheets, CancellationToken ct = default)
    {
        using var workbook = new XLWorkbook();

        foreach (var (sheetName, data) in sheets)
        {
            var type = data.GetType();
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var listType = typeof(List<>).MakeGenericType(type.GetGenericArguments()[0]);
                var addMethod = listType.GetMethod("Add");
                var itemType = type.GetGenericArguments()[0];
                var properties = itemType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var worksheet = workbook.Worksheets.Add(sheetName);

                for (int col = 0; col < properties.Length; col++)
                {
                    var cell = worksheet.Cell(1, col + 1);
                    cell.Value = properties[col].Name;
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                var enumerator = ((System.Collections.IEnumerable)data).GetEnumerator();
                int row = 2;
                while (enumerator.MoveNext())
                {
                    var item = enumerator.Current!;
                    for (int col = 0; col < properties.Length; col++)
                    {
                        var value = properties[col].GetValue(item);
                        worksheet.Cell(row, col + 1).Value = value?.ToString() ?? string.Empty;
                    }
                    row++;
                }
            }
        }

        var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return Task.FromResult(stream.ToArray());
    }

    public Task<IReadOnlyList<T>> ImportAsync<T>(byte[] fileContent, CancellationToken ct = default) where T : new()
    {
        var results = new List<T>();

        using var stream = new MemoryStream(fileContent);
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.First();
        var usedRange = worksheet.RangeUsed();
        if (usedRange == null) return Task.FromResult<IReadOnlyList<T>>(results);

        var headerRow = usedRange.FirstRow();
        var headerCount = (int)(usedRange.LastColumnUsed()?.ColumnNumber() ?? 0);
        var headerMap = new Dictionary<int, PropertyInfo>();
        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        for (int col = 1; col <= headerCount && col <= properties.Length; col++)
        {
            var headerText = headerRow.Cell(col).GetString().Trim();
            var prop = properties.FirstOrDefault(p =>
                string.Equals(p.Name, headerText, StringComparison.OrdinalIgnoreCase));
            if (prop != null) headerMap[col] = prop;
        }

        foreach (var row in usedRange.RowsUsed().Skip(1))
        {
            var item = new T();
            foreach (var (col, prop) in headerMap)
            {
                var cellText = row.Cell(col).GetString();
                if (prop.CanWrite && !string.IsNullOrWhiteSpace(cellText))
                    SetPropertyValue(item, prop, cellText);
            }
            results.Add(item);
        }

        _logger.LogInformation("Excel imported: {Count} rows into type {Type}", results.Count, typeof(T).Name);
        return Task.FromResult<IReadOnlyList<T>>(results);
    }

    private static void SetPropertyValue(object target, PropertyInfo property, string cellValue)
    {
        if (string.IsNullOrWhiteSpace(cellValue)) return;

        try
        {
            if (property.PropertyType == typeof(string))
                property.SetValue(target, cellValue);
            else if (property.PropertyType == typeof(Guid) || property.PropertyType == typeof(Guid?))
                property.SetValue(target, Guid.Parse(cellValue));
            else if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
                property.SetValue(target, int.Parse(cellValue, NumberStyles.Any, CultureInfo.InvariantCulture));
            else if (property.PropertyType == typeof(decimal) || property.PropertyType == typeof(decimal?))
                property.SetValue(target, decimal.Parse(cellValue, NumberStyles.Any, CultureInfo.InvariantCulture));
            else if (property.PropertyType == typeof(double) || property.PropertyType == typeof(double?))
                property.SetValue(target, double.Parse(cellValue, NumberStyles.Any, CultureInfo.InvariantCulture));
            else if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
                property.SetValue(target, DateTime.Parse(cellValue, CultureInfo.InvariantCulture));
            else if (property.PropertyType == typeof(bool) || property.PropertyType == typeof(bool?))
                property.SetValue(target, bool.Parse(cellValue));
            else
                property.SetValue(target, Convert.ChangeType(cellValue,
                    Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType,
                    CultureInfo.InvariantCulture));
        }
        catch
        {
            // Skip invalid conversions silently
        }
    }
}

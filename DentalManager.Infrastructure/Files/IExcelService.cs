namespace DentalManager.Infrastructure.Files;

public interface IExcelService
{
    Task<byte[]> ExportAsync<T>(IEnumerable<T> data, string sheetName = "Sheet1", CancellationToken ct = default);
    Task<byte[]> ExportMultipleSheetsAsync(Dictionary<string, object> sheets, CancellationToken ct = default);
    Task<IReadOnlyList<T>> ImportAsync<T>(byte[] fileContent, CancellationToken ct = default) where T : new();
}

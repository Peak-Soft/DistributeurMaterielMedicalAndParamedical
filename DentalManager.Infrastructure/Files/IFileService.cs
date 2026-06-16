namespace DentalManager.Infrastructure.Files;

public interface IFileService
{
    Task<string> SaveAsync(byte[] content, string fileName, string? subDirectory = null, CancellationToken ct = default);
    Task<string> SaveFromStreamAsync(Stream stream, string fileName, string? subDirectory = null, CancellationToken ct = default);
    Task<byte[]> ReadAsync(string filePath, CancellationToken ct = default);
    Task<Stream> OpenReadAsync(string filePath, CancellationToken ct = default);
    Task<bool> ExistsAsync(string filePath, CancellationToken ct = default);
    Task DeleteAsync(string filePath, CancellationToken ct = default);
    Task<string> GetFullPathAsync(string relativePath, CancellationToken ct = default);
    string GetRelativePath(string fullPath);
    string BuildFileName(string baseName, string extension);
}

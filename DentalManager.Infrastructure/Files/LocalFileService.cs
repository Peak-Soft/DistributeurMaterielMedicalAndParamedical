using Microsoft.Extensions.Logging;

namespace DentalManager.Infrastructure.Files;

public class LocalFileService : IFileService
{
    private readonly string _rootPath;
    private readonly ILogger<LocalFileService> _logger;

    public LocalFileService(string rootPath, ILogger<LocalFileService> logger)
    {
        _rootPath = rootPath;
        _logger = logger;

        if (!Directory.Exists(_rootPath))
            Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(byte[] content, string fileName, string? subDirectory = null, CancellationToken ct = default)
    {
        var targetDir = subDirectory != null
            ? Path.Combine(_rootPath, subDirectory)
            : _rootPath;

        if (!Directory.Exists(targetDir))
            Directory.CreateDirectory(targetDir);

        var fullPath = Path.Combine(targetDir, fileName);
        await File.WriteAllBytesAsync(fullPath, content, ct);
        _logger.LogInformation("File saved: {Path}", GetRelativePath(fullPath));
        return GetRelativePath(fullPath);
    }

    public async Task<string> SaveFromStreamAsync(Stream stream, string fileName, string? subDirectory = null, CancellationToken ct = default)
    {
        var targetDir = subDirectory != null
            ? Path.Combine(_rootPath, subDirectory)
            : _rootPath;

        if (!Directory.Exists(targetDir))
            Directory.CreateDirectory(targetDir);

        var fullPath = Path.Combine(targetDir, fileName);
        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        await stream.CopyToAsync(fileStream, ct);
        _logger.LogInformation("File saved from stream: {Path}", GetRelativePath(fullPath));
        return GetRelativePath(fullPath);
    }

    public async Task<byte[]> ReadAsync(string filePath, CancellationToken ct = default)
    {
        var fullPath = Path.IsPathRooted(filePath) ? filePath : Path.Combine(_rootPath, filePath);
        return await File.ReadAllBytesAsync(fullPath, ct);
    }

    public Task<Stream> OpenReadAsync(string filePath, CancellationToken ct = default)
    {
        var fullPath = Path.IsPathRooted(filePath) ? filePath : Path.Combine(_rootPath, filePath);
        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
        return Task.FromResult(stream);
    }

    public Task<bool> ExistsAsync(string filePath, CancellationToken ct = default)
    {
        var fullPath = Path.IsPathRooted(filePath) ? filePath : Path.Combine(_rootPath, filePath);
        return Task.FromResult(File.Exists(fullPath));
    }

    public Task DeleteAsync(string filePath, CancellationToken ct = default)
    {
        var fullPath = Path.IsPathRooted(filePath) ? filePath : Path.Combine(_rootPath, filePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("File deleted: {Path}", GetRelativePath(fullPath));
        }
        return Task.CompletedTask;
    }

    public Task<string> GetFullPathAsync(string relativePath, CancellationToken ct = default)
        => Task.FromResult(Path.Combine(_rootPath, relativePath));

    public string GetRelativePath(string fullPath)
        => Path.GetRelativePath(_rootPath, fullPath);

    public string BuildFileName(string baseName, string extension)
        => $"{SanitizeFileName(baseName)}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";

    private static string SanitizeFileName(string name)
        => string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
}

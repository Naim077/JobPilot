using System.Security.Cryptography;

namespace JP.Web.UI.Services;

public sealed record StoredFileResult(
    string StorageKey,
    string FileName,
    string ContentType,
    long SizeBytes,
    string Sha256Hex);

public sealed class LocalDocumentStorageService
{
    private readonly string _rootPath;

    public LocalDocumentStorageService(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configured = configuration["JobPilot:VaultRootPath"] ?? "App_Data/Vault";
        _rootPath = Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(environment.ContentRootPath, configured);
    }

    public async Task<StoredFileResult> SaveAsync(Guid userId, IFormFile file, CancellationToken cancellationToken = default)
    {
        var safeFileName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(safeFileName))
            safeFileName = "document.bin";

        var userFolder = Path.Combine(_rootPath, userId.ToString("N"));
        Directory.CreateDirectory(userFolder);

        var uniqueName = $"{Guid.CreateVersion7():N}_{safeFileName}";
        var fullPath = Path.Combine(userFolder, uniqueName);
        var storageKey = $"{userId:N}/{uniqueName}";

        await using var sourceStream = file.OpenReadStream();
        await using var targetStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);

        using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[81920];
        int bytesRead;
        while ((bytesRead = await sourceStream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            hasher.AppendData(buffer, 0, bytesRead);
            await targetStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
        }

        var hashBytes = hasher.GetHashAndReset();
        var sha256Hex = Convert.ToHexString(hashBytes).ToLowerInvariant();
        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        return new StoredFileResult(storageKey, safeFileName, contentType, file.Length, sha256Hex);
    }

    public string? ResolvePhysicalPath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
            return null;

        var normalized = storageKey.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, normalized));
        var rootFull = Path.GetFullPath(_rootPath);

        if (!fullPath.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase))
            return null;

        return File.Exists(fullPath) ? fullPath : null;
    }

    public void TryDelete(string storageKey)
    {
        var path = ResolvePhysicalPath(storageKey);
        if (path is not null)
        {
            try { File.Delete(path); } catch { /* best-effort cleanup */ }
        }
    }
}

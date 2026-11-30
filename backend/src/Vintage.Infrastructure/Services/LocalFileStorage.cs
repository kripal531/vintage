using Microsoft.Extensions.Options;
using Vintage.Application.Abstractions;
using Vintage.Application.Common;

namespace Vintage.Infrastructure.Services;

public class UploadOptions
{
    /// <summary>Physical folder that is served as static files (set by the API to wwwroot/uploads).</summary>
    public string RootPath { get; set; } = "";
    public string PublicBasePath { get; set; } = "/uploads";
    public long MaxBytes { get; set; } = 5 * 1024 * 1024;
}

/// <summary>Stores images on local disk. Swap for an object-storage implementation (S3, Azure Blob) in production.</summary>
public class LocalFileStorage(IOptions<UploadOptions> options) : IFileStorage
{
    private static readonly Dictionary<string, (string Ext, string Mime, byte[][] Signatures)> Allowed = new()
    {
        ["jpg"] = (".jpg", "image/jpeg", [[0xFF, 0xD8, 0xFF]]),
        ["png"] = (".png", "image/png", [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]]),
        ["webp"] = (".webp", "image/webp", [[0x52, 0x49, 0x46, 0x46]]),
    };

    public async Task<StoredFile> SaveImageAsync(Stream content, string originalFileName, long length, CancellationToken ct = default)
    {
        var o = options.Value;
        if (length <= 0) throw new AppValidationException("file", "The file is empty.");
        if (length > o.MaxBytes) throw new AppValidationException("file", $"Images must be {o.MaxBytes / 1024 / 1024} MB or smaller.");

        var ext = Path.GetExtension(originalFileName).ToLowerInvariant().TrimStart('.');
        if (ext == "jpeg") ext = "jpg";
        if (!Allowed.TryGetValue(ext, out var kind))
            throw new AppValidationException("file", "Only JPG, PNG or WebP images are allowed.");

        // Read into memory (bounded by MaxBytes) so we can verify the real file signature, not just the extension.
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, ct);
        var bytes = buffer.ToArray();
        var signatureOk = kind.Signatures.Any(sig => bytes.Length >= sig.Length && bytes.AsSpan(0, sig.Length).SequenceEqual(sig));
        if (ext == "webp") signatureOk &= bytes.Length > 12 && bytes.AsSpan(8, 4).SequenceEqual("WEBP"u8);
        if (!signatureOk) throw new AppValidationException("file", "The file content does not match an allowed image type.");

        var now = DateTime.UtcNow;
        var relativeDir = Path.Combine(now.ToString("yyyy"), now.ToString("MM"));
        var dir = Path.Combine(o.RootPath, relativeDir);
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid():N}{kind.Ext}";
        await File.WriteAllBytesAsync(Path.Combine(dir, fileName), bytes, ct);

        var url = $"{o.PublicBasePath.TrimEnd('/')}/{now:yyyy}/{now:MM}/{fileName}";
        return new StoredFile(url, fileName, bytes.Length, kind.Mime);
    }
}

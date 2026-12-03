using KadenaFiesta.Services;

namespace KadenaFiesta.Infrastructure;

public sealed class ImageUploads
{
    private static readonly string[] Allowed = { ".jpg", ".jpeg", ".png", ".webp" };
    private readonly IWebHostEnvironment _env;
    public ImageUploads(IWebHostEnvironment env) => _env = env;

    public async Task<string?> SaveAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (Array.IndexOf(Allowed, ext) < 0) throw new KadenaException("Pictures must be JPG, PNG or WebP files.");
        if (file.Length > 2 * 1024 * 1024) throw new KadenaException("Pictures must be 2 MB or smaller.");
        var dir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using var stream = File.Create(Path.Combine(dir, name));
        await file.CopyToAsync(stream);
        return $"/uploads/{name}";
    }
}

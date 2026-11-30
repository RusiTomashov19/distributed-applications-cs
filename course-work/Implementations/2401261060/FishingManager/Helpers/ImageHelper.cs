namespace FishingManager.Helpers;

public static class ImageHelper
{
    private static readonly string[] Allowed = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long MaxBytes = 2 * 1024 * 1024; // 2 MB

    // Връща текст на грешка или null, ако всичко е наред
    public static string? Validate(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Allowed.Contains(ext))
            return "Позволени са само снимки: jpg, png, webp, gif.";
        if (file.Length > MaxBytes)
            return "Снимката трябва да е до 2 MB.";
        return null;
    }

    public static async Task<string> SaveAsync(IFormFile file, IWebHostEnvironment env, string folder)
    {
        var dir = Path.Combine(env.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(dir);

        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
        using var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{folder}/{fileName}";
    }

    public static void Delete(string? path, IWebHostEnvironment env)
    {
        if (string.IsNullOrEmpty(path) || !path.StartsWith("/uploads/")) return;

        var full = Path.Combine(env.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full)) File.Delete(full);
    }
}
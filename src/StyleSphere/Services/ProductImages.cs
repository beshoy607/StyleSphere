namespace StyleSphere.Services;

// Stores product pictures. The file name and type a browser sends cannot be
// trusted, so the type is read from the first bytes and the name is our own.
public class ProductImages(IWebHostEnvironment environment)
{
    private const long MaximumBytes = 5 * 1024 * 1024;

    private static readonly (byte[] Signature, string Extension)[] KnownTypes =
    [
        ([0xFF, 0xD8, 0xFF], ".jpg"),
        ([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], ".png"),
        ("GIF8"u8.ToArray(), ".gif"),
    ];

    private string Folder => Path.Combine(environment.WebRootPath, "images", "products");

    public static async Task<string?> CheckAsync(IFormFile file)
    {
        if (file.Length > MaximumBytes) return "Image size must be less than 5MB.";
        return await ExtensionAsync(file) is null ? "Only JPG, PNG, and GIF images are allowed." : null;
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        var extension = await ExtensionAsync(file) ?? throw new InvalidOperationException("Not an image.");
        var name = $"{Guid.NewGuid():N}{extension}";
        Directory.CreateDirectory(Folder);
        await using var target = File.Create(Path.Combine(Folder, name));
        await file.CopyToAsync(target);
        return name;
    }

    public void Delete(string? name)
    {
        if (!string.IsNullOrEmpty(name)) File.Delete(Path.Combine(Folder, Path.GetFileName(name)));
    }

    private static async Task<string?> ExtensionAsync(IFormFile file)
    {
        var start = new byte[8];
        await using var stream = file.OpenReadStream();
        var length = await stream.ReadAtLeastAsync(start, start.Length, throwOnEndOfStream: false);
        return KnownTypes.FirstOrDefault(type => start.AsSpan(0, length).StartsWith(type.Signature)).Extension;
    }
}

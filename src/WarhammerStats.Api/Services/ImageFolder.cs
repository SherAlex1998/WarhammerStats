using ImageMagick;

namespace WarhammerStats.Api.Services;

public sealed class ImageFolder
{
    public const int MaxFileSize = 20 * 1024 * 1024;

    public static readonly ImageFolder Tables = new("Tables", 480, 352);
    public static readonly ImageFolder News = new("News", 960, 640);

    private static readonly Dictionary<string, MagickFormat> Formats = new()
    {
        ["image/jpeg"] = MagickFormat.Jpeg,
        ["image/png"] = MagickFormat.Png,
        ["image/webp"] = MagickFormat.WebP,
    };

    private readonly uint _width;
    private readonly uint _height;

    private ImageFolder(string name, uint width, uint height)
    {
        UrlPath = $"/api/images/{name.ToLowerInvariant()}";
        DiskPath = Path.Combine(AppContext.BaseDirectory, "Images", name);
        _width = width;
        _height = height;
    }

    public string UrlPath { get; }
    public string DiskPath { get; }

    public string? FindUrl(string? imageFile)
    {
        return imageFile is null ? null : $"{UrlPath}/{imageFile}";
    }

    public async Task<string?> TrySaveAsync(
        long ownerId, Stream picture, string contentType, CancellationToken cancellationToken)
    {
        var isKnown = Formats.TryGetValue(contentType, out var format);
        if (!isKnown) return null;

        try
        {
            using var image = new MagickImage(picture, format);
            image.AutoOrient();
            image.Resize(new MagickGeometry(_width, _height) { FillArea = true });
            image.Crop(_width, _height, Gravity.Center);
            image.Strip();

            var imageFile = $"{ownerId}-{Guid.NewGuid():N}.webp";
            await image.WriteAsync(Path.Combine(DiskPath, imageFile), MagickFormat.WebP, cancellationToken);
            return imageFile;
        }
        catch (MagickException)
        {
            return null;
        }
    }

    public void Delete(string? imageFile)
    {
        if (imageFile is not null) File.Delete(Path.Combine(DiskPath, imageFile));
    }
}

using ImageMagick;

namespace WarhammerStats.Api.Services;

public static class TableImages
{
    public const string UrlPath = "/api/images/tables";
    public const int MaxFileSize = 20 * 1024 * 1024;

    public static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Images", "Tables");

    private const uint TileWidth = 480;
    private const uint TileHeight = 352;

    private static readonly Dictionary<string, MagickFormat> Formats = new()
    {
        ["image/jpeg"] = MagickFormat.Jpeg,
        ["image/png"] = MagickFormat.Png,
        ["image/webp"] = MagickFormat.WebP,
    };

    public static string? FindUrl(string? imageFile)
    {
        return imageFile is null ? null : $"{UrlPath}/{imageFile}";
    }

    public static async Task<string?> TrySaveAsync(
        int tableNumber, Stream picture, string contentType, CancellationToken cancellationToken)
    {
        var isKnown = Formats.TryGetValue(contentType, out var format);
        if (!isKnown) return null;

        try
        {
            using var image = new MagickImage(picture, format);
            image.AutoOrient();
            image.Resize(new MagickGeometry(TileWidth, TileHeight) { FillArea = true });
            image.Crop(TileWidth, TileHeight, Gravity.Center);
            image.Strip();

            var imageFile = $"{tableNumber}-{Guid.NewGuid():N}.webp";
            await image.WriteAsync(Path.Combine(Folder, imageFile), MagickFormat.WebP, cancellationToken);
            return imageFile;
        }
        catch (MagickException)
        {
            return null;
        }
    }

    public static void Delete(string imageFile)
    {
        File.Delete(Path.Combine(Folder, imageFile));
    }
}

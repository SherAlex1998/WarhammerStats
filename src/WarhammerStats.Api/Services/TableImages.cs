namespace WarhammerStats.Api.Services;

public static class TableImages
{
    public const string UrlPath = "/api/images/tables";

    public static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Images", "Tables");

    public static string? FindUrl(string? imageFile)
    {
        return imageFile is null ? null : $"{UrlPath}/{imageFile}";
    }
}

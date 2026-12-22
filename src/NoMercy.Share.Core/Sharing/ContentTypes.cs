namespace NoMercy.Share.Core.Sharing;

/// <summary>The media type of a file by its extension; a type this app does not know is a plain binary file.</summary>
public static class ContentTypes
{
    public const string Json = "application/json";

    public static string For(string extension) =>
        extension.ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".mp4" => "video/mp4",
            ".webm" => "video/webm",
            _ => "application/octet-stream",
        };
}

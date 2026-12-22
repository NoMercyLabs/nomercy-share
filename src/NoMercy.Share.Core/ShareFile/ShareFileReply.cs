using System.Text.Json;

namespace NoMercy.Share.Core.ShareFile;

/// <summary>What the share-a-file start prints: one JSON line with the link, or the plain reason it failed.</summary>
public sealed record ShareFileReply(bool Ok, string? Link, string Path, string? Error)
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static ShareFileReply Success(string link, string path) => new(true, link, path, null);

    public static ShareFileReply Failure(string path, string key, params object[] args) => new(false, null, path, Strings.Get(key, args));

    /// <summary>One line, no line break: ok, link, path, error. A field with no value is null.</summary>
    public string ToJsonLine() => JsonSerializer.Serialize(this, Json);
}

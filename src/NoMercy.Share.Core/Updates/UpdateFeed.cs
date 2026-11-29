namespace NoMercy.Share.Core.Updates;

/// <summary>Turns the configured update source into the place the release list is read from.</summary>
public static class UpdateFeed
{
    private const string GitHubPrefix = "https://github.com/";

    /// <summary>A GitHub repository is read from its latest release's files: the API refuses after 60 anonymous requests an hour.</summary>
    public static string Address(string source) =>
        source.StartsWith(GitHubPrefix, StringComparison.OrdinalIgnoreCase)
            ? $"{source.TrimEnd('/')}/releases/latest/download"
            : source;
}

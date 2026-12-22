namespace NoMercy.Share.Core.ShareFile;

/// <summary>One file another program asked to share.</summary>
/// <param name="FilePath">The path after the share argument; empty when none followed it.</param>
/// <param name="CopyLink">True unless the caller asked to leave the clipboard alone.</param>
public sealed record ShareFileRequest(string FilePath, bool CopyLink);

namespace EuFuiEncontrado.Mvc.Media;

public sealed class MediaAssetViewModel
{
    public string Name { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long? SizeBytes { get; init; }
    public DateTimeOffset? Updated { get; init; }
}

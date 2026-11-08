namespace EuFuiEncontrado.Mvc.Media;
public sealed class MediaStorageOptions
{
    public const string SectionName = "MediaStorage";
    public string BucketName { get; set; } = string.Empty;
    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
}

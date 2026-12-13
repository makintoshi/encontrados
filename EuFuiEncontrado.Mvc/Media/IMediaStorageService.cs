namespace EuFuiEncontrado.Mvc.Media;
public interface IMediaStorageService
{
    Task<IReadOnlyList<MediaAssetViewModel>> ListImagesAsync(CancellationToken cancellationToken = default);
    Task<string> UploadImageAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);
}

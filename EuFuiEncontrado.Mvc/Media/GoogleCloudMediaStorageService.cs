using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Options;

namespace EuFuiEncontrado.Mvc.Media;

public sealed class GoogleCloudMediaStorageService(
    StorageClient storageClient,
    IOptions<MediaStorageOptions> options,
    ILogger<GoogleCloudMediaStorageService> logger) : IMediaStorageService
{
    private readonly MediaStorageOptions settings = options.Value;


    public Task<IReadOnlyList<MediaAssetViewModel>> ListImagesAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(settings.BucketName))
            throw new InvalidOperationException("O bucket de mídia não foi configurado.");

        cancellationToken.ThrowIfCancellationRequested();
        var assets = storageClient.ListObjects(settings.BucketName, "site/")
            .Where(item => !string.IsNullOrWhiteSpace(item.Name))
            .OrderByDescending(item => item.UpdatedDateTimeOffset)
            .Take(200)
            .Select(item => new MediaAssetViewModel
            {
                Name = item.Name!,
                Url = $"https://storage.googleapis.com/{settings.BucketName}/" +
                      string.Join("/", item.Name!.Split('/').Select(Uri.EscapeDataString)),
                ContentType = item.ContentType ?? "image",
                SizeBytes = (long?) item.Size,
                Updated = item.UpdatedDateTimeOffset
            })
            .ToList();

        return Task.FromResult<IReadOnlyList<MediaAssetViewModel>>(assets);
    }

    public async Task<string> UploadImageAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(settings.BucketName))
            throw new InvalidOperationException("O bucket de mídia não foi configurado.");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var objectName = $"site/{DateTime.UtcNow:yyyy/MM}/{Guid.NewGuid():N}{extension}";
        
        await storageClient.UploadObjectAsync(
            settings.BucketName, objectName, contentType, content,
            null, cancellationToken: cancellationToken);

        logger.LogInformation("Imagem enviada para o bucket {Bucket}, objeto {ObjectName}.", settings.BucketName, objectName);
        return $"https://storage.googleapis.com/{settings.BucketName}/{objectName}";
    }
}

using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using ECommerce.Application.ServiceInterfaces;
using ECommerce.Core.Settings;
using ECommerce.Model.Dto;
using Microsoft.Extensions.Options;

namespace ECommerce.Application.Services;

public class AzureBlobService : IBlobService
{
    private readonly BlobContainerClient _container;
    private readonly AzureBlobSettings _blobSettings;

    private static readonly HashSet<string> _dangerousExtensions =
    [
        ".exe", ".bat", ".cmd", ".sh", ".ps1",
        ".php", ".asp", ".aspx", ".js", ".html"
    ];

    public AzureBlobService(IOptions<AzureBlobSettings> options)
    {
        _blobSettings = options.Value;

        var serviceClient = new BlobServiceClient(_blobSettings.ConnectionString);
        _container = serviceClient.GetBlobContainerClient(_blobSettings.ContainerName);
    }

    public async Task<BlobUploadResponseDto> UploadAsync(
        BlobUploadRequestDto request,
        CancellationToken ct = default)
    {
        // Validate content type
        if (_blobSettings.AllowedContentTypes!.Any() &&
            !_blobSettings.AllowedContentTypes!.Contains(request.ContentType,
                StringComparer.OrdinalIgnoreCase))
        {
            return new BlobUploadResponseDto(false,
                $"Content type '{request.ContentType}' is not allowed.");
        }

        // Validate file size
        if (request.Content.CanSeek && request.Content.Length > _blobSettings.MaxFileSizeBytes)
        {
            return new BlobUploadResponseDto(false,
                $"File exceeds the maximum allowed size of " +
                $"{_blobSettings.MaxFileSizeBytes / (1024 * 1024)} MB.");
        }

        // Sanitize filename and block dangerous extensions
        var safeName = SanitizeFileName(request.FileName);
        var extension = Path.GetExtension(safeName).ToLowerInvariant();

        if (_dangerousExtensions.Contains(extension))
            return new BlobUploadResponseDto(false, $"File extension '{extension}' is not permitted.");

        // Build blob path: optional folder prefix + unique name
        var uniqueName = BuildBlobName(safeName, request.Folder);

        try
        {
            await _container.CreateIfNotExistsAsync(
                PublicAccessType.None, cancellationToken: ct);

            var blobClient = _container.GetBlobClient(uniqueName);

            var uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = request.ContentType,
                    ContentDisposition = $"inline; filename=\"{safeName}\"",
                },
                // Overwrite = false: never silently replace an existing blob
                // (unique naming above makes collisions extremely unlikely)
            };

            await blobClient.UploadAsync(request.Content, uploadOptions, ct);

            return new BlobUploadResponseDto(
                true,
                "Upload successful.",
                BlobName: uniqueName,
                Url: blobClient.Uri.ToString());
        }
        catch (RequestFailedException ex)
        {
            return new BlobUploadResponseDto(false, $"Azure error: {ex.ErrorCode} — {ex.Message}");
        }
    }

    public async Task<BlobDownloadResponseDto> DownloadAsync(
        string blobName,
        CancellationToken ct = default)
    {
        try
        {
            var blobClient = _container.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync(ct))
                return new BlobDownloadResponseDto(false, "Blob not found.");

            var download = await blobClient.DownloadStreamingAsync(cancellationToken: ct);
            var properties = await blobClient.GetPropertiesAsync(cancellationToken: ct);
            var contentType = properties.Value.ContentType;
            var fileName = Path.GetFileName(blobName);

            return new BlobDownloadResponseDto(
                true,
                Content: download.Value.Content,
                ContentType: contentType,
                FileName: fileName);
        }
        catch (RequestFailedException ex)
        {
            return new BlobDownloadResponseDto(false, $"Azure error: {ex.ErrorCode} — {ex.Message}");
        }
    }

    public async Task<BlobDeleteResponseDto> DeleteAsync(
        string blobName,
        CancellationToken ct = default)
    {
        try
        {
            var blobClient = _container.GetBlobClient(blobName);
            var deleted = await blobClient.DeleteIfExistsAsync(
                DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: ct);

            return deleted
                ? new BlobDeleteResponseDto(true, "Blob deleted successfully.")
                : new BlobDeleteResponseDto(false, "Blob not found.");
        }
        catch (RequestFailedException ex)
        {
            return new BlobDeleteResponseDto(false, $"Azure error: {ex.ErrorCode} — {ex.Message}");
        }
    }

    public async Task<bool> ExistsAsync(string blobName, CancellationToken ct = default)
    {
        var blobClient = _container.GetBlobClient(blobName);
        return await blobClient.ExistsAsync(ct);
    }

    public async Task<IEnumerable<BlobInfoDto>> ListAsync(
        string? prefix = null,
        CancellationToken ct = default)
    {
        var results = new List<BlobInfoDto>();

        await foreach (var item in _container.GetBlobsAsync(
            prefix: prefix, cancellationToken: ct, traits: BlobTraits.All, states: BlobStates.All))
        {
            var blobClient = _container.GetBlobClient(item.Name);

            results.Add(new BlobInfoDto(
                BlobName: item.Name,
                Url: blobClient.Uri.ToString(),
                SizeBytes: item.Properties.ContentLength ?? 0,
                ContentType: item.Properties.ContentType,
                LastModified: item.Properties.LastModified));
        }

        return results;
    }

    public string GetSasUrl(string blobName, TimeSpan expiry)
    {
        var blobClient = _container.GetBlobClient(blobName);

        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = _blobSettings.ContainerName,
            BlobName = blobName,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.Add(expiry),
        };
        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        return blobClient.GenerateSasUri(sasBuilder).ToString();
    }

    private static string BuildBlobName(string fileName, string? folder)
    {
        var uniqueId = Guid.NewGuid().ToString("N");
        var extension = Path.GetExtension(fileName);
        var stem = Path.GetFileNameWithoutExtension(fileName);
        var unique = $"{stem}_{uniqueId}{extension}";

        return string.IsNullOrWhiteSpace(folder)
            ? unique
            : $"{folder.Trim('/')}/{unique}";
    }

    private static string SanitizeFileName(string fileName)
    {
        var safe = Path.GetFileName(fileName); // strip any path traversal
        foreach (var c in Path.GetInvalidFileNameChars())
            safe = safe.Replace(c, '_');
        return safe;
    }
}

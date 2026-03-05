using ECommerce.Model.Dto;

namespace ECommerce.Application.ServiceInterfaces;

public interface IBlobService
{
    Task<BlobUploadResponseDto> UploadAsync(BlobUploadRequestDto request, CancellationToken ct = default);
    Task<BlobDownloadResponseDto> DownloadAsync(string blobName, CancellationToken ct = default);
    Task<BlobDeleteResponseDto> DeleteAsync(string blobName, CancellationToken ct = default);
    Task<bool> ExistsAsync(string blobName, CancellationToken ct = default);
    Task<IEnumerable<BlobInfoDto>> ListAsync(string? prefix = null, CancellationToken ct = default);
    string GetSasUrl(string blobName, TimeSpan expiry);
}

namespace ECommerce.Model.Dto;

public record BlobUploadRequestDto(
    Stream Content,
    string FileName,
    string ContentType,
    string? Folder = null
);

public record BlobUploadResponseDto(
    bool Success,
    string? Message = null,
    string? BlobName = null,
    string? Url = null
);

public record BlobDownloadResponseDto(
    bool Success,
    string? Message = null,
    Stream? Content = null,
    string? ContentType = null,
    string? FileName = null
);

public record BlobDeleteResponseDto(
    bool Success,
    string? Message = null
);

public record BlobInfoDto(
    string BlobName,
    string Url,
    long SizeBytes,
    string? ContentType,
    DateTimeOffset? LastModified
);

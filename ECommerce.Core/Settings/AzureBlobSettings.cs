namespace ECommerce.Core.Settings;

public class AzureBlobSettings
{
    public const string SettingName = "AzureBlobStorage";

    public string? ConnectionString { get; set; }
    public string? ContainerName { get; set; }
    public int? MaxFileSizeBytes { get; set; }
    public ICollection<string>? AllowedContentTypes { get; set; }
}

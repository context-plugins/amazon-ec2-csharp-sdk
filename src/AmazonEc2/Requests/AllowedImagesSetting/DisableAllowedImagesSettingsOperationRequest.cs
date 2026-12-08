using AmazonEc2.Models;

namespace AmazonEc2.Requests.AllowedImagesSetting;

/// <summary>
/// The inputs of the DisableAllowedImagesSettings operation.
/// </summary>
public sealed record DisableAllowedImagesSettingsOperationRequest
{
    public required ActionDisableAllowedImagesSettingsRequest Body { get; init; }
}

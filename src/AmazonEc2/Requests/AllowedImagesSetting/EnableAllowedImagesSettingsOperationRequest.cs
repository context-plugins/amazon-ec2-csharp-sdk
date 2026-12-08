using AmazonEc2.Models;

namespace AmazonEc2.Requests.AllowedImagesSetting;

/// <summary>
/// The inputs of the EnableAllowedImagesSettings operation.
/// </summary>
public sealed record EnableAllowedImagesSettingsOperationRequest
{
    public required ActionEnableAllowedImagesSettingsRequest Body { get; init; }
}

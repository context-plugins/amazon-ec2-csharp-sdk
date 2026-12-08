using AmazonEc2.Models;

namespace AmazonEc2.Requests.AllowedImagesSetting;

/// <summary>
/// The inputs of the GetAllowedImagesSettings operation.
/// </summary>
public sealed record GetAllowedImagesSettingsOperationRequest
{
    public required ActionGetAllowedImagesSettingsRequest Body { get; init; }
}

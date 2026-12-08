using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceImageCriteriaInAllowedImagesSettings operation.
/// </summary>
public sealed record ReplaceImageCriteriaInAllowedImagesSettingsOperationRequest
{
    public required ActionReplaceImageCriteriaInAllowedImagesSettingsRequest Body { get; init; }
}

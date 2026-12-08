using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the EnableImage operation.
/// </summary>
public sealed record EnableImageOperationRequest
{
    public required ActionEnableImageRequest Body { get; init; }
}

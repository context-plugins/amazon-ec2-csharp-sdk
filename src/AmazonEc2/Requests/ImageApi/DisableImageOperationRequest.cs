using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the DisableImage operation.
/// </summary>
public sealed record DisableImageOperationRequest
{
    public required ActionDisableImageRequest Body { get; init; }
}

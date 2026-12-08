using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DetachImageWatermark operation.
/// </summary>
public sealed record DetachImageWatermarkOperationRequest
{
    public required ActionDetachImageWatermarkRequest Body { get; init; }
}

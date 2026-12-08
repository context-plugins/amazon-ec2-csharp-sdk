using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AttachImageWatermark operation.
/// </summary>
public sealed record AttachImageWatermarkOperationRequest
{
    public required ActionAttachImageWatermarkRequest Body { get; init; }
}

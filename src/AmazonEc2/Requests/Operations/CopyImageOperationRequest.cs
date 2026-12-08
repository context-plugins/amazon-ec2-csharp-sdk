using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CopyImage operation.
/// </summary>
public sealed record CopyImageOperationRequest
{
    public required ActionCopyImageRequest Body { get; init; }
}

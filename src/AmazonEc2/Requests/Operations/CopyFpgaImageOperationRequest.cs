using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CopyFpgaImage operation.
/// </summary>
public sealed record CopyFpgaImageOperationRequest
{
    public required ActionCopyFpgaImageRequest Body { get; init; }
}

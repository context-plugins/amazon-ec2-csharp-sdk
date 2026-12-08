using AmazonEc2.Models;

namespace AmazonEc2.Requests.FpgaImageApi;

/// <summary>
/// The inputs of the CreateFpgaImage operation.
/// </summary>
public sealed record CreateFpgaImageOperationRequest
{
    public required ActionCreateFpgaImageRequest Body { get; init; }
}

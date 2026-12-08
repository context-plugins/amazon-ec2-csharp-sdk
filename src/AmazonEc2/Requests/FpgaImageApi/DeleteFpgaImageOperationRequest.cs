using AmazonEc2.Models;

namespace AmazonEc2.Requests.FpgaImageApi;

/// <summary>
/// The inputs of the DeleteFpgaImage operation.
/// </summary>
public sealed record DeleteFpgaImageOperationRequest
{
    public required ActionDeleteFpgaImageRequest Body { get; init; }
}

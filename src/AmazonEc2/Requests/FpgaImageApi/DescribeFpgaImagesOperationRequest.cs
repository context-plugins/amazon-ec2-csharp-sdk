using AmazonEc2.Models;

namespace AmazonEc2.Requests.FpgaImageApi;

/// <summary>
/// The inputs of the DescribeFpgaImages operation.
/// </summary>
public sealed record DescribeFpgaImagesOperationRequest
{
    public required ActionDescribeFpgaImagesRequest Body { get; init; }
}

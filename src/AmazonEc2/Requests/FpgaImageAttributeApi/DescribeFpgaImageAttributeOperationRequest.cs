using AmazonEc2.Models;

namespace AmazonEc2.Requests.FpgaImageAttributeApi;

/// <summary>
/// The inputs of the DescribeFpgaImageAttribute operation.
/// </summary>
public sealed record DescribeFpgaImageAttributeOperationRequest
{
    public required ActionDescribeFpgaImageAttributeRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeFastLaunchImages operation.
/// </summary>
public sealed record DescribeFastLaunchImagesOperationRequest
{
    public required ActionDescribeFastLaunchImagesRequest Body { get; init; }
}

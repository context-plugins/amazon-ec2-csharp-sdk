using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityBlockExtensionOfferings operation.
/// </summary>
public sealed record DescribeCapacityBlockExtensionOfferingsOperationRequest
{
    public required ActionDescribeCapacityBlockExtensionOfferingsRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReservedInstancesOfferings operation.
/// </summary>
public sealed record DescribeReservedInstancesOfferingsOperationRequest
{
    public required ActionDescribeReservedInstancesOfferingsRequest Body { get; init; }
}

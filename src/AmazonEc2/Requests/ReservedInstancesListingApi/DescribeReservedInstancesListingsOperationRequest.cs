using AmazonEc2.Models;

namespace AmazonEc2.Requests.ReservedInstancesListingApi;

/// <summary>
/// The inputs of the DescribeReservedInstancesListings operation.
/// </summary>
public sealed record DescribeReservedInstancesListingsOperationRequest
{
    public required ActionDescribeReservedInstancesListingsRequest Body { get; init; }
}

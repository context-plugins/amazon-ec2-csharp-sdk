using AmazonEc2.Models;

namespace AmazonEc2.Requests.ReservedInstancesListingApi;

/// <summary>
/// The inputs of the CreateReservedInstancesListing operation.
/// </summary>
public sealed record CreateReservedInstancesListingOperationRequest
{
    public required ActionCreateReservedInstancesListingRequest Body { get; init; }
}

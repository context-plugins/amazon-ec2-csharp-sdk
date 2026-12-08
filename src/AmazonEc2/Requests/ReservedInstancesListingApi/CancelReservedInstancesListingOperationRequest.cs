using AmazonEc2.Models;

namespace AmazonEc2.Requests.ReservedInstancesListingApi;

/// <summary>
/// The inputs of the CancelReservedInstancesListing operation.
/// </summary>
public sealed record CancelReservedInstancesListingOperationRequest
{
    public required ActionCancelReservedInstancesListingRequest Body { get; init; }
}

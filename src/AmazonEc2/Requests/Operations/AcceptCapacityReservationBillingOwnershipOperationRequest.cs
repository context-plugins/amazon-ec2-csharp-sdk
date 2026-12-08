using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AcceptCapacityReservationBillingOwnership operation.
/// </summary>
public sealed record AcceptCapacityReservationBillingOwnershipOperationRequest
{
    public required ActionAcceptCapacityReservationBillingOwnershipRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RejectCapacityReservationBillingOwnership operation.
/// </summary>
public sealed record RejectCapacityReservationBillingOwnershipOperationRequest
{
    public required ActionRejectCapacityReservationBillingOwnershipRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssociateCapacityReservationBillingOwner operation.
/// </summary>
public sealed record AssociateCapacityReservationBillingOwnerOperationRequest
{
    public required ActionAssociateCapacityReservationBillingOwnerRequest Body { get; init; }
}

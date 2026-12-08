using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateCapacityReservationBillingOwner operation.
/// </summary>
public sealed record DisassociateCapacityReservationBillingOwnerOperationRequest
{
    public required ActionDisassociateCapacityReservationBillingOwnerRequest Body { get; init; }
}

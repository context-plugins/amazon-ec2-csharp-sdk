using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UpdateInterruptibleCapacityReservationAllocation operation.
/// </summary>
public sealed record UpdateInterruptibleCapacityReservationAllocationOperationRequest
{
    public required ActionUpdateInterruptibleCapacityReservationAllocationRequest Body { get; init; }
}

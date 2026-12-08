using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateInterruptibleCapacityReservationAllocation operation.
/// </summary>
public sealed record CreateInterruptibleCapacityReservationAllocationOperationRequest
{
    public required ActionCreateInterruptibleCapacityReservationAllocationRequest Body { get; init; }
}

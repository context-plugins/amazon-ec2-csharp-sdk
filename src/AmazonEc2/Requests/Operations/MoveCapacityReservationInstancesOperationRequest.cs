using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the MoveCapacityReservationInstances operation.
/// </summary>
public sealed record MoveCapacityReservationInstancesOperationRequest
{
    public required ActionMoveCapacityReservationInstancesRequest Body { get; init; }
}

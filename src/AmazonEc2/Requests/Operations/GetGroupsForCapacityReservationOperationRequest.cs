using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetGroupsForCapacityReservation operation.
/// </summary>
public sealed record GetGroupsForCapacityReservationOperationRequest
{
    public required ActionGetGroupsForCapacityReservationRequest Body { get; init; }
}

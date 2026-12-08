using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetCapacityReservationUsage operation.
/// </summary>
public sealed record GetCapacityReservationUsageOperationRequest
{
    public required ActionGetCapacityReservationUsageRequest Body { get; init; }
}

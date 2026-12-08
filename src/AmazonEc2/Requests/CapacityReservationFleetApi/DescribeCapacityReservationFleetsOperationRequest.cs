using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityReservationFleetApi;

/// <summary>
/// The inputs of the DescribeCapacityReservationFleets operation.
/// </summary>
public sealed record DescribeCapacityReservationFleetsOperationRequest
{
    public required ActionDescribeCapacityReservationFleetsRequest Body { get; init; }
}

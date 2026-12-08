using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityReservationTopology operation.
/// </summary>
public sealed record DescribeCapacityReservationTopologyOperationRequest
{
    public required ActionDescribeCapacityReservationTopologyRequest Body { get; init; }
}

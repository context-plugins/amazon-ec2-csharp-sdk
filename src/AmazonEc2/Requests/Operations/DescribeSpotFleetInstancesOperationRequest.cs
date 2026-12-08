using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSpotFleetInstances operation.
/// </summary>
public sealed record DescribeSpotFleetInstancesOperationRequest
{
    public required ActionDescribeSpotFleetInstancesRequest Body { get; init; }
}

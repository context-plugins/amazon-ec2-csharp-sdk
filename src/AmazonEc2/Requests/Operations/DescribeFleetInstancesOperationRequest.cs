using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeFleetInstances operation.
/// </summary>
public sealed record DescribeFleetInstancesOperationRequest
{
    public required ActionDescribeFleetInstancesRequest Body { get; init; }
}

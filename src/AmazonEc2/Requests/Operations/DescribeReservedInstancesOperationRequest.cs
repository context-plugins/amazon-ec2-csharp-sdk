using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReservedInstances operation.
/// </summary>
public sealed record DescribeReservedInstancesOperationRequest
{
    public required ActionDescribeReservedInstancesRequest Body { get; init; }
}

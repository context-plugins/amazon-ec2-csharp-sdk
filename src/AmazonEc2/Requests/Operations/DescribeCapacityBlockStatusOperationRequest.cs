using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityBlockStatus operation.
/// </summary>
public sealed record DescribeCapacityBlockStatusOperationRequest
{
    public required ActionDescribeCapacityBlockStatusRequest Body { get; init; }
}

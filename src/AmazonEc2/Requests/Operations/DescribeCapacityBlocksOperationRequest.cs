using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityBlocks operation.
/// </summary>
public sealed record DescribeCapacityBlocksOperationRequest
{
    public required ActionDescribeCapacityBlocksRequest Body { get; init; }
}

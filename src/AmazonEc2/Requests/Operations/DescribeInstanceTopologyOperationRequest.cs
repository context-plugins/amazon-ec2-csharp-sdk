using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInstanceTopology operation.
/// </summary>
public sealed record DescribeInstanceTopologyOperationRequest
{
    public required ActionDescribeInstanceTopologyRequest Body { get; init; }
}

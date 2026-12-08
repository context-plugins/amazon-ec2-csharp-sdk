using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the DescribeInstances operation.
/// </summary>
public sealed record DescribeInstancesOperationRequest
{
    public required ActionDescribeInstancesRequest Body { get; init; }
}

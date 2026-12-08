using AmazonEc2.Models;

namespace AmazonEc2.Requests.Instances;

/// <summary>
/// The inputs of the DescribeInstanceStatus operation.
/// </summary>
public sealed record DescribeInstanceStatusOperationRequest
{
    public required ActionDescribeInstanceStatusRequest Body { get; init; }
}

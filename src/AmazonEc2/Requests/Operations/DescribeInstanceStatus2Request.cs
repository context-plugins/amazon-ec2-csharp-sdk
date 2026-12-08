using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInstanceStatus2 operation.
/// </summary>
public sealed record DescribeInstanceStatus2Request
{
    public required ActionDescribeInstanceStatusRequest Body { get; init; }
}

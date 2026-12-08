using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceAttributeApi;

/// <summary>
/// The inputs of the DescribeInstanceAttribute operation.
/// </summary>
public sealed record DescribeInstanceAttributeOperationRequest
{
    public required ActionDescribeInstanceAttributeRequest Body { get; init; }
}

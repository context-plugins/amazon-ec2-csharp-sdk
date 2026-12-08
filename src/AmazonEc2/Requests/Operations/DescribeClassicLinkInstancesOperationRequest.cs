using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeClassicLinkInstances operation.
/// </summary>
public sealed record DescribeClassicLinkInstancesOperationRequest
{
    public required ActionDescribeClassicLinkInstancesRequest Body { get; init; }
}

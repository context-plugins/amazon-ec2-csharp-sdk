using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeHosts operation.
/// </summary>
public sealed record DescribeHostsOperationRequest
{
    public required ActionDescribeHostsRequest Body { get; init; }
}

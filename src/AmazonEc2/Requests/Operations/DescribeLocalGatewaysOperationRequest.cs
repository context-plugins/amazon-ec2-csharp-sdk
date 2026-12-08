using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeLocalGateways operation.
/// </summary>
public sealed record DescribeLocalGatewaysOperationRequest
{
    public required ActionDescribeLocalGatewaysRequest Body { get; init; }
}

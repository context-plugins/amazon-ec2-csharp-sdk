using AmazonEc2.Models;

namespace AmazonEc2.Requests.NatGatewayApi;

/// <summary>
/// The inputs of the DescribeNatGateways operation.
/// </summary>
public sealed record DescribeNatGatewaysOperationRequest
{
    public required ActionDescribeNatGatewaysRequest Body { get; init; }
}

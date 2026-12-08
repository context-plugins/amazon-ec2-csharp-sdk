using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnGatewayApi;

/// <summary>
/// The inputs of the DescribeVpnGateways operation.
/// </summary>
public sealed record DescribeVpnGatewaysOperationRequest
{
    public required ActionDescribeVpnGatewaysRequest Body { get; init; }
}

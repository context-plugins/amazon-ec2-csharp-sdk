using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnGatewayApi;

/// <summary>
/// The inputs of the DetachVpnGateway operation.
/// </summary>
public sealed record DetachVpnGatewayOperationRequest
{
    public required ActionDetachVpnGatewayRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnGatewayApi;

/// <summary>
/// The inputs of the AttachVpnGateway operation.
/// </summary>
public sealed record AttachVpnGatewayOperationRequest
{
    public required ActionAttachVpnGatewayRequest Body { get; init; }
}

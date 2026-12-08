using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnGatewayApi;

/// <summary>
/// The inputs of the DeleteVpnGateway operation.
/// </summary>
public sealed record DeleteVpnGatewayOperationRequest
{
    public required ActionDeleteVpnGatewayRequest Body { get; init; }
}

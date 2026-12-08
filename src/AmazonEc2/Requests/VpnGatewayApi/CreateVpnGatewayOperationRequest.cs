using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnGatewayApi;

/// <summary>
/// The inputs of the CreateVpnGateway operation.
/// </summary>
public sealed record CreateVpnGatewayOperationRequest
{
    public required ActionCreateVpnGatewayRequest Body { get; init; }
}

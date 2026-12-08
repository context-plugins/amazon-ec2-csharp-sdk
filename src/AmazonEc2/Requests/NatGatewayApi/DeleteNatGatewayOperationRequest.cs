using AmazonEc2.Models;

namespace AmazonEc2.Requests.NatGatewayApi;

/// <summary>
/// The inputs of the DeleteNatGateway operation.
/// </summary>
public sealed record DeleteNatGatewayOperationRequest
{
    public required ActionDeleteNatGatewayRequest Body { get; init; }
}

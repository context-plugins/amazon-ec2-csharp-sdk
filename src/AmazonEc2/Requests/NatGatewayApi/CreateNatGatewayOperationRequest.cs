using AmazonEc2.Models;

namespace AmazonEc2.Requests.NatGatewayApi;

/// <summary>
/// The inputs of the CreateNatGateway operation.
/// </summary>
public sealed record CreateNatGatewayOperationRequest
{
    public required ActionCreateNatGatewayRequest Body { get; init; }
}

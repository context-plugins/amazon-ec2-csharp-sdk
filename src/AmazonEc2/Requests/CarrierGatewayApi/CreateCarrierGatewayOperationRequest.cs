using AmazonEc2.Models;

namespace AmazonEc2.Requests.CarrierGatewayApi;

/// <summary>
/// The inputs of the CreateCarrierGateway operation.
/// </summary>
public sealed record CreateCarrierGatewayOperationRequest
{
    public required ActionCreateCarrierGatewayRequest Body { get; init; }
}

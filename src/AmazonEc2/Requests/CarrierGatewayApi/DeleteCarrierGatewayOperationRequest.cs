using AmazonEc2.Models;

namespace AmazonEc2.Requests.CarrierGatewayApi;

/// <summary>
/// The inputs of the DeleteCarrierGateway operation.
/// </summary>
public sealed record DeleteCarrierGatewayOperationRequest
{
    public required ActionDeleteCarrierGatewayRequest Body { get; init; }
}

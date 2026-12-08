using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayApi;

/// <summary>
/// The inputs of the DeleteTransitGateway operation.
/// </summary>
public sealed record DeleteTransitGatewayOperationRequest
{
    public required ActionDeleteTransitGatewayRequest Body { get; init; }
}

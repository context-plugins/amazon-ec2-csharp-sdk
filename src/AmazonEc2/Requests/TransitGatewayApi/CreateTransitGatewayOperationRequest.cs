using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayApi;

/// <summary>
/// The inputs of the CreateTransitGateway operation.
/// </summary>
public sealed record CreateTransitGatewayOperationRequest
{
    public required ActionCreateTransitGatewayRequest Body { get; init; }
}

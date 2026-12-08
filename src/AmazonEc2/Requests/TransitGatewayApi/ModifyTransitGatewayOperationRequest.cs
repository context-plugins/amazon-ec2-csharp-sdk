using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayApi;

/// <summary>
/// The inputs of the ModifyTransitGateway operation.
/// </summary>
public sealed record ModifyTransitGatewayOperationRequest
{
    public required ActionModifyTransitGatewayRequest Body { get; init; }
}

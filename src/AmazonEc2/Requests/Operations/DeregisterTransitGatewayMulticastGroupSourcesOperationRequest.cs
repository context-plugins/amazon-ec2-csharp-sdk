using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeregisterTransitGatewayMulticastGroupSources operation.
/// </summary>
public sealed record DeregisterTransitGatewayMulticastGroupSourcesOperationRequest
{
    public required ActionDeregisterTransitGatewayMulticastGroupSourcesRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RegisterTransitGatewayMulticastGroupSources operation.
/// </summary>
public sealed record RegisterTransitGatewayMulticastGroupSourcesOperationRequest
{
    public required ActionRegisterTransitGatewayMulticastGroupSourcesRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayMulticastDomain operation.
/// </summary>
public sealed record DeleteTransitGatewayMulticastDomainOperationRequest
{
    public required ActionDeleteTransitGatewayMulticastDomainRequest Body { get; init; }
}

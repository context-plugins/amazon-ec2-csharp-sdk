using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainApi;

/// <summary>
/// The inputs of the AssociateTransitGatewayMulticastDomain operation.
/// </summary>
public sealed record AssociateTransitGatewayMulticastDomainOperationRequest
{
    public required ActionAssociateTransitGatewayMulticastDomainRequest Body { get; init; }
}

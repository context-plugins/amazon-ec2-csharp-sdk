using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainAssociationApi;

/// <summary>
/// The inputs of the GetTransitGatewayMulticastDomainAssociations operation.
/// </summary>
public sealed record GetTransitGatewayMulticastDomainAssociationsOperationRequest
{
    public required ActionGetTransitGatewayMulticastDomainAssociationsRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainAssociationApi;

/// <summary>
/// The inputs of the AcceptTransitGatewayMulticastDomainAssociations operation.
/// </summary>
public sealed record AcceptTransitGatewayMulticastDomainAssociationsOperationRequest
{
    public required ActionAcceptTransitGatewayMulticastDomainAssociationsRequest Body { get; init; }
}

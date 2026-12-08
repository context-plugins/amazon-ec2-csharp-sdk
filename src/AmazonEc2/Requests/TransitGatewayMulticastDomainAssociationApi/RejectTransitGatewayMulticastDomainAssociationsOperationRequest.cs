using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainAssociationApi;

/// <summary>
/// The inputs of the RejectTransitGatewayMulticastDomainAssociations operation.
/// </summary>
public sealed record RejectTransitGatewayMulticastDomainAssociationsOperationRequest
{
    public required ActionRejectTransitGatewayMulticastDomainAssociationsRequest Body { get; init; }
}

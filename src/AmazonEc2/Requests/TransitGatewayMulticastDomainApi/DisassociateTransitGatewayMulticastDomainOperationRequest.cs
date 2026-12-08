using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainApi;

/// <summary>
/// The inputs of the DisassociateTransitGatewayMulticastDomain operation.
/// </summary>
public sealed record DisassociateTransitGatewayMulticastDomainOperationRequest
{
    public required ActionDisassociateTransitGatewayMulticastDomainRequest Body { get; init; }
}

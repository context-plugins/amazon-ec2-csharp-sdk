using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainApi;

/// <summary>
/// The inputs of the CreateTransitGatewayMulticastDomain operation.
/// </summary>
public sealed record CreateTransitGatewayMulticastDomainOperationRequest
{
    public required ActionCreateTransitGatewayMulticastDomainRequest Body { get; init; }
}

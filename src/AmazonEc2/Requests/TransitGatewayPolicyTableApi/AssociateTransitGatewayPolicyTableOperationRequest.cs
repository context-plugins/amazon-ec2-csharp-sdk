using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableApi;

/// <summary>
/// The inputs of the AssociateTransitGatewayPolicyTable operation.
/// </summary>
public sealed record AssociateTransitGatewayPolicyTableOperationRequest
{
    public required ActionAssociateTransitGatewayPolicyTableRequest Body { get; init; }
}

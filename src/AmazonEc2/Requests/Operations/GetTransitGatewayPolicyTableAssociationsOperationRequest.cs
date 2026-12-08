using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetTransitGatewayPolicyTableAssociations operation.
/// </summary>
public sealed record GetTransitGatewayPolicyTableAssociationsOperationRequest
{
    public required ActionGetTransitGatewayPolicyTableAssociationsRequest Body { get; init; }
}

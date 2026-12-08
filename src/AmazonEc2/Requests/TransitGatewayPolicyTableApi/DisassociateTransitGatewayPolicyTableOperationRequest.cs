using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableApi;

/// <summary>
/// The inputs of the DisassociateTransitGatewayPolicyTable operation.
/// </summary>
public sealed record DisassociateTransitGatewayPolicyTableOperationRequest
{
    public required ActionDisassociateTransitGatewayPolicyTableRequest Body { get; init; }
}

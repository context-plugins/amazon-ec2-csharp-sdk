using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayPolicyTable operation.
/// </summary>
public sealed record DeleteTransitGatewayPolicyTableOperationRequest
{
    public required ActionDeleteTransitGatewayPolicyTableRequest Body { get; init; }
}

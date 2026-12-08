using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableEntryApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayPolicyTableEntry operation.
/// </summary>
public sealed record DeleteTransitGatewayPolicyTableEntryOperationRequest
{
    public required ActionDeleteTransitGatewayPolicyTableEntryRequest Body { get; init; }
}

using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableEntryApi;

/// <summary>
/// The inputs of the ModifyTransitGatewayPolicyTableEntry operation.
/// </summary>
public sealed record ModifyTransitGatewayPolicyTableEntryOperationRequest
{
    public required ActionModifyTransitGatewayPolicyTableEntryRequest Body { get; init; }
}

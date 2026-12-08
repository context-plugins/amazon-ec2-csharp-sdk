using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableEntryApi;

/// <summary>
/// The inputs of the CreateTransitGatewayPolicyTableEntry operation.
/// </summary>
public sealed record CreateTransitGatewayPolicyTableEntryOperationRequest
{
    public required ActionCreateTransitGatewayPolicyTableEntryRequest Body { get; init; }
}

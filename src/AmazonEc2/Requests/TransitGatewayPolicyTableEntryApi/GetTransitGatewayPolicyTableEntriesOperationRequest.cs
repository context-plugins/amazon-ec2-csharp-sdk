using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableEntryApi;

/// <summary>
/// The inputs of the GetTransitGatewayPolicyTableEntries operation.
/// </summary>
public sealed record GetTransitGatewayPolicyTableEntriesOperationRequest
{
    public required ActionGetTransitGatewayPolicyTableEntriesRequest Body { get; init; }
}

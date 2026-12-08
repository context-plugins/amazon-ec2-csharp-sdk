using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMeteringPolicyEntryApi;

/// <summary>
/// The inputs of the GetTransitGatewayMeteringPolicyEntries operation.
/// </summary>
public sealed record GetTransitGatewayMeteringPolicyEntriesOperationRequest
{
    public required ActionGetTransitGatewayMeteringPolicyEntriesRequest Body { get; init; }
}

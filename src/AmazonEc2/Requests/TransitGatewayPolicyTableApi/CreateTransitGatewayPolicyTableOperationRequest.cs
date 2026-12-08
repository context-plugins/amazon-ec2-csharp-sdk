using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableApi;

/// <summary>
/// The inputs of the CreateTransitGatewayPolicyTable operation.
/// </summary>
public sealed record CreateTransitGatewayPolicyTableOperationRequest
{
    public required ActionCreateTransitGatewayPolicyTableRequest Body { get; init; }
}

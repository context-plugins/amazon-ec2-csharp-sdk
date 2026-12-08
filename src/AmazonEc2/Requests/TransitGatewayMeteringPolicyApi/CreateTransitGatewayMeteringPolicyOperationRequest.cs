using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMeteringPolicyApi;

/// <summary>
/// The inputs of the CreateTransitGatewayMeteringPolicy operation.
/// </summary>
public sealed record CreateTransitGatewayMeteringPolicyOperationRequest
{
    public required ActionCreateTransitGatewayMeteringPolicyRequest Body { get; init; }
}

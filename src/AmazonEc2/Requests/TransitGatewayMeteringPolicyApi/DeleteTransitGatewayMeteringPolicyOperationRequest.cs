using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMeteringPolicyApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayMeteringPolicy operation.
/// </summary>
public sealed record DeleteTransitGatewayMeteringPolicyOperationRequest
{
    public required ActionDeleteTransitGatewayMeteringPolicyRequest Body { get; init; }
}

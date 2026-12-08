using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMeteringPolicyApi;

/// <summary>
/// The inputs of the ModifyTransitGatewayMeteringPolicy operation.
/// </summary>
public sealed record ModifyTransitGatewayMeteringPolicyOperationRequest
{
    public required ActionModifyTransitGatewayMeteringPolicyRequest Body { get; init; }
}

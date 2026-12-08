using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMeteringPolicyApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayMeteringPolicies operation.
/// </summary>
public sealed record DescribeTransitGatewayMeteringPoliciesOperationRequest
{
    public required ActionDescribeTransitGatewayMeteringPoliciesRequest Body { get; init; }
}

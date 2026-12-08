using AmazonEc2.Models;

namespace AmazonEc2.Requests.EgressOnlyInternetGatewayApi;

/// <summary>
/// The inputs of the DescribeEgressOnlyInternetGateways operation.
/// </summary>
public sealed record DescribeEgressOnlyInternetGatewaysOperationRequest
{
    public required ActionDescribeEgressOnlyInternetGatewaysRequest Body { get; init; }
}

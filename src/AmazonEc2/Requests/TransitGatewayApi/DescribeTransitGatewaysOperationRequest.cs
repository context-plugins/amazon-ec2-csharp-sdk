using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayApi;

/// <summary>
/// The inputs of the DescribeTransitGateways operation.
/// </summary>
public sealed record DescribeTransitGatewaysOperationRequest
{
    public required ActionDescribeTransitGatewaysRequest Body { get; init; }
}

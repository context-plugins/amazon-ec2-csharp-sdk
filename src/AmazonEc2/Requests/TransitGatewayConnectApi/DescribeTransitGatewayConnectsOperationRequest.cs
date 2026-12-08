using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayConnectApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayConnects operation.
/// </summary>
public sealed record DescribeTransitGatewayConnectsOperationRequest
{
    public required ActionDescribeTransitGatewayConnectsRequest Body { get; init; }
}

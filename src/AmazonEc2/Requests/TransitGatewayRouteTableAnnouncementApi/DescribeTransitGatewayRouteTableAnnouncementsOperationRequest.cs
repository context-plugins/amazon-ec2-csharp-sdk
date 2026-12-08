using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableAnnouncementApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayRouteTableAnnouncements operation.
/// </summary>
public sealed record DescribeTransitGatewayRouteTableAnnouncementsOperationRequest
{
    public required ActionDescribeTransitGatewayRouteTableAnnouncementsRequest Body { get; init; }
}

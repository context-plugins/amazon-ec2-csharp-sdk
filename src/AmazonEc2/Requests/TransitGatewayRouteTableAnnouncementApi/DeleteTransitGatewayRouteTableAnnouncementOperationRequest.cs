using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableAnnouncementApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayRouteTableAnnouncement operation.
/// </summary>
public sealed record DeleteTransitGatewayRouteTableAnnouncementOperationRequest
{
    public required ActionDeleteTransitGatewayRouteTableAnnouncementRequest Body { get; init; }
}

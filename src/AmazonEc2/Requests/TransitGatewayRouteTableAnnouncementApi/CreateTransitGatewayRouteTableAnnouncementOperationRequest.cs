using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableAnnouncementApi;

/// <summary>
/// The inputs of the CreateTransitGatewayRouteTableAnnouncement operation.
/// </summary>
public sealed record CreateTransitGatewayRouteTableAnnouncementOperationRequest
{
    public required ActionCreateTransitGatewayRouteTableAnnouncementRequest Body { get; init; }
}

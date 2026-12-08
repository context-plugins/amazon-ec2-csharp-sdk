using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateTransitGatewayRouteTableAnnouncementResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTableAnnouncement")]
    public TransitGatewayRouteTableAnnouncement? TransitGatewayRouteTableAnnouncement { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

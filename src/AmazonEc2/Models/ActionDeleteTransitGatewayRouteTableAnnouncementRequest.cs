using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDeleteTransitGatewayRouteTableAnnouncementRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteTransitGatewayRouteTableAnnouncement";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The transit gateway route table ID that's being deleted.
    /// </summary>
    [JsonPropertyName("TransitGatewayRouteTableAnnouncementId")]
    public required string TransitGatewayRouteTableAnnouncementId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

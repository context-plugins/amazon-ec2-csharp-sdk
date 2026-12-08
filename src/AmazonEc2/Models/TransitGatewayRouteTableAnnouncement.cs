using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayRouteTableAnnouncement
{
    /// <summary>
    /// The ID of the transit gateway route table announcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTableAnnouncementId")]
    public string? TransitGatewayRouteTableAnnouncementId { get; init; }

    /// <summary>
    /// The ID of the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The ID of the core network for the transit gateway route table announcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkId")]
    public string? CoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the peer transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerTransitGatewayId")]
    public string? PeerTransitGatewayId { get; init; }

    /// <summary>
    /// The ID of the core network ID for the peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerCoreNetworkId")]
    public string? PeerCoreNetworkId { get; init; }

    /// <summary>
    /// The ID of the peering attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeeringAttachmentId")]
    public string? PeeringAttachmentId { get; init; }

    /// <summary>
    /// The direction for the route table announcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnnouncementDirection")]
    public AnnouncementDirection? AnnouncementDirection { get; init; }

    /// <summary>
    /// The ID of the transit gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTableId")]
    public string? TransitGatewayRouteTableId { get; init; }

    /// <summary>
    /// The state of the transit gateway announcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi? State { get; init; }

    /// <summary>
    /// The timestamp when the transit gateway route table announcement was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The key-value pairs associated with the route table announcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayRouteTableAnnouncement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayRouteTableAnnouncementId.ValueEquals(other.TransitGatewayRouteTableAnnouncementId)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && CoreNetworkId.ValueEquals(other.CoreNetworkId)
            && PeerTransitGatewayId.ValueEquals(other.PeerTransitGatewayId)
            && PeerCoreNetworkId.ValueEquals(other.PeerCoreNetworkId)
            && PeeringAttachmentId.ValueEquals(other.PeeringAttachmentId)
            && AnnouncementDirection.ValueEquals(other.AnnouncementDirection)
            && TransitGatewayRouteTableId.ValueEquals(other.TransitGatewayRouteTableId)
            && State.ValueEquals(other.State)
            && CreationTime.ValueEquals(other.CreationTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayRouteTableAnnouncementId);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(CoreNetworkId);
        hash.AddValue(PeerTransitGatewayId);
        hash.AddValue(PeerCoreNetworkId);
        hash.AddValue(PeeringAttachmentId);
        hash.AddValue(AnnouncementDirection);
        hash.AddValue(TransitGatewayRouteTableId);
        hash.AddValue(State);
        hash.AddValue(CreationTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TrafficMirrorSession
{
    /// <summary>
    /// The ID for the Traffic Mirror session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorSessionId")]
    public string? TrafficMirrorSessionId { get; init; }

    /// <summary>
    /// The ID of the Traffic Mirror target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorTargetId")]
    public string? TrafficMirrorTargetId { get; init; }

    /// <summary>
    /// The ID of the Traffic Mirror filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorFilterId")]
    public string? TrafficMirrorFilterId { get; init; }

    /// <summary>
    /// The ID of the Traffic Mirror session's network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The ID of the account that owns the Traffic Mirror session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The number of bytes in each packet to mirror. These are the bytes after the VXLAN header. To mirror a subset, set this to the length (in bytes) to mirror. For example, if you set this value to 100, then the first 100 bytes that meet the filter criteria are copied to the target. Do not specify this parameter when you want to mirror the entire packet
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PacketLength")]
    public int? PacketLength { get; init; }

    /// <summary>
    /// The session number determines the order in which sessions are evaluated when an interface is used by multiple sessions. The first session with a matching filter is the one that mirrors the packets. Valid values are 1-32766.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionNumber")]
    public int? SessionNumber { get; init; }

    /// <summary>
    /// The virtual network ID associated with the Traffic Mirror session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualNetworkId")]
    public int? VirtualNetworkId { get; init; }

    /// <summary>
    /// The description of the Traffic Mirror session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags assigned to the Traffic Mirror session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrafficMirrorSession? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrafficMirrorSessionId.ValueEquals(other.TrafficMirrorSessionId)
            && TrafficMirrorTargetId.ValueEquals(other.TrafficMirrorTargetId)
            && TrafficMirrorFilterId.ValueEquals(other.TrafficMirrorFilterId)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && OwnerId.ValueEquals(other.OwnerId)
            && PacketLength.ValueEquals(other.PacketLength)
            && SessionNumber.ValueEquals(other.SessionNumber)
            && VirtualNetworkId.ValueEquals(other.VirtualNetworkId)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrafficMirrorSessionId);
        hash.AddValue(TrafficMirrorTargetId);
        hash.AddValue(TrafficMirrorFilterId);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(OwnerId);
        hash.AddValue(PacketLength);
        hash.AddValue(SessionNumber);
        hash.AddValue(VirtualNetworkId);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

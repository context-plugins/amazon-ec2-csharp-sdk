using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyTrafficMirrorSessionRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyTrafficMirrorSession";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Traffic Mirror session.
    /// </summary>
    [JsonPropertyName("TrafficMirrorSessionId")]
    public required string TrafficMirrorSessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Traffic Mirror target. The target must be in the same VPC as the source, or have a VPC peering connection with the source.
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
    /// The number of bytes in each packet to mirror. These are bytes after the VXLAN header. To mirror a subset, set this to the length (in bytes) to mirror. For example, if you set this value to 100, then the first 100 bytes that meet the filter criteria are copied to the target. Do not specify this parameter when you want to mirror the entire packet. For sessions with Network Load Balancer (NLB) traffic mirror targets, the default PacketLength will be set to 8500. Valid values are 1-8500. Setting a PacketLength greater than 8500 will result in an error response.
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
    /// The virtual network ID of the Traffic Mirror session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualNetworkId")]
    public int? VirtualNetworkId { get; init; }

    /// <summary>
    /// The description to assign to the Traffic Mirror session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The properties that you want to remove from the Traffic Mirror session. When you remove a property from a Traffic Mirror session, the property is set to the default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveFields")]
    public IReadOnlyList<RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi>? RemoveFields { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyTrafficMirrorSessionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TrafficMirrorSessionId.ValueEquals(other.TrafficMirrorSessionId)
            && TrafficMirrorTargetId.ValueEquals(other.TrafficMirrorTargetId)
            && TrafficMirrorFilterId.ValueEquals(other.TrafficMirrorFilterId)
            && PacketLength.ValueEquals(other.PacketLength)
            && SessionNumber.ValueEquals(other.SessionNumber)
            && VirtualNetworkId.ValueEquals(other.VirtualNetworkId)
            && Description.ValueEquals(other.Description)
            && RemoveFields.ValueEquals(other.RemoveFields)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TrafficMirrorSessionId);
        hash.AddValue(TrafficMirrorTargetId);
        hash.AddValue(TrafficMirrorFilterId);
        hash.AddValue(PacketLength);
        hash.AddValue(SessionNumber);
        hash.AddValue(VirtualNetworkId);
        hash.AddValue(Description);
        hash.AddValue(RemoveFields);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

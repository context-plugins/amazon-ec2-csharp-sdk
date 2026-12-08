using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TrafficMirrorFilter
{
    /// <summary>
    /// The ID of the Traffic Mirror filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorFilterId")]
    public string? TrafficMirrorFilterId { get; init; }

    /// <summary>
    /// Information about the ingress rules that are associated with the Traffic Mirror filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngressFilterRules")]
    public IReadOnlyList<TrafficMirrorFilterRule>? IngressFilterRules { get; init; }

    /// <summary>
    /// Information about the egress rules that are associated with the Traffic Mirror filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EgressFilterRules")]
    public IReadOnlyList<TrafficMirrorFilterRule>? EgressFilterRules { get; init; }

    /// <summary>
    /// The network service traffic that is associated with the Traffic Mirror filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkServices")]
    public IReadOnlyList<NetworkService>? NetworkServices { get; init; }

    /// <summary>
    /// The description of the Traffic Mirror filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags assigned to the Traffic Mirror filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrafficMirrorFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrafficMirrorFilterId.ValueEquals(other.TrafficMirrorFilterId)
            && IngressFilterRules.ValueEquals(other.IngressFilterRules)
            && EgressFilterRules.ValueEquals(other.EgressFilterRules)
            && NetworkServices.ValueEquals(other.NetworkServices)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrafficMirrorFilterId);
        hash.AddValue(IngressFilterRules);
        hash.AddValue(EgressFilterRules);
        hash.AddValue(NetworkServices);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

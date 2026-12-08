using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TrafficMirrorFilterRuleAmazonElasticComputeCloudTrafficMirrorFilterRuleApi
{
    /// <summary>
    /// The ID of the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorFilterRuleId")]
    public string? TrafficMirrorFilterRuleId { get; init; }

    /// <summary>
    /// The ID of the Traffic Mirror filter that the rule is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorFilterId")]
    public string? TrafficMirrorFilterId { get; init; }

    /// <summary>
    /// The traffic direction assigned to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficDirection")]
    public TrafficDirectionTrafficMirrorFilterRule? TrafficDirection { get; init; }

    /// <summary>
    /// The rule number of the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleNumber")]
    public int? RuleNumber { get; init; }

    /// <summary>
    /// The action assigned to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleAction")]
    public RuleActionTrafficMirrorFilterRule? RuleAction { get; init; }

    /// <summary>
    /// The protocol assigned to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public int? Protocol { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPortRange")]
    public TrafficMirrorPortRange? DestinationPortRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePortRange")]
    public TrafficMirrorPortRange? SourcePortRange { get; init; }

    /// <summary>
    /// The destination CIDR block assigned to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidrBlock")]
    public string? DestinationCidrBlock { get; init; }

    /// <summary>
    /// The source CIDR block assigned to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCidrBlock")]
    public string? SourceCidrBlock { get; init; }

    /// <summary>
    /// The description of the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Tags on Traffic Mirroring filter rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrafficMirrorFilterRuleAmazonElasticComputeCloudTrafficMirrorFilterRuleApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrafficMirrorFilterRuleId.ValueEquals(other.TrafficMirrorFilterRuleId)
            && TrafficMirrorFilterId.ValueEquals(other.TrafficMirrorFilterId)
            && TrafficDirection.ValueEquals(other.TrafficDirection)
            && RuleNumber.ValueEquals(other.RuleNumber)
            && RuleAction.ValueEquals(other.RuleAction)
            && Protocol.ValueEquals(other.Protocol)
            && DestinationPortRange.ValueEquals(other.DestinationPortRange)
            && SourcePortRange.ValueEquals(other.SourcePortRange)
            && DestinationCidrBlock.ValueEquals(other.DestinationCidrBlock)
            && SourceCidrBlock.ValueEquals(other.SourceCidrBlock)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrafficMirrorFilterRuleId);
        hash.AddValue(TrafficMirrorFilterId);
        hash.AddValue(TrafficDirection);
        hash.AddValue(RuleNumber);
        hash.AddValue(RuleAction);
        hash.AddValue(Protocol);
        hash.AddValue(DestinationPortRange);
        hash.AddValue(SourcePortRange);
        hash.AddValue(DestinationCidrBlock);
        hash.AddValue(SourceCidrBlock);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

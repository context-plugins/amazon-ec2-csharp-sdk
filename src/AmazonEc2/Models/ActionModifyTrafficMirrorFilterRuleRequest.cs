using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyTrafficMirrorFilterRuleRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyTrafficMirrorFilterRule";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Traffic Mirror rule.
    /// </summary>
    [JsonPropertyName("TrafficMirrorFilterRuleId")]
    public required string TrafficMirrorFilterRuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of traffic to assign to the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficDirection")]
    public TrafficDirectionVariantAdwutu? TrafficDirection { get; init; }

    /// <summary>
    /// The number of the Traffic Mirror rule. This number must be unique for each Traffic Mirror rule in a given direction. The rules are processed in ascending order by rule number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleNumber")]
    public int? RuleNumber { get; init; }

    /// <summary>
    /// The action to assign to the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleAction")]
    public RuleActionVariantHsxsjk? RuleAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPortRange")]
    public TrafficMirrorPortRangeRequest? DestinationPortRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePortRange")]
    public TrafficMirrorPortRangeRequest? SourcePortRange { get; init; }

    /// <summary>
    /// The protocol, for example TCP, to assign to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public int? Protocol { get; init; }

    /// <summary>
    /// The destination CIDR block to assign to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidrBlock")]
    public string? DestinationCidrBlock { get; init; }

    /// <summary>
    /// The source CIDR block to assign to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCidrBlock")]
    public string? SourceCidrBlock { get; init; }

    /// <summary>
    /// The description to assign to the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The properties that you want to remove from the Traffic Mirror filter rule. When you remove a property from a Traffic Mirror filter rule, the property is set to the default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveFields")]
    public IReadOnlyList<RemoveField>? RemoveFields { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyTrafficMirrorFilterRuleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TrafficMirrorFilterRuleId.ValueEquals(other.TrafficMirrorFilterRuleId)
            && TrafficDirection.ValueEquals(other.TrafficDirection)
            && RuleNumber.ValueEquals(other.RuleNumber)
            && RuleAction.ValueEquals(other.RuleAction)
            && DestinationPortRange.ValueEquals(other.DestinationPortRange)
            && SourcePortRange.ValueEquals(other.SourcePortRange)
            && Protocol.ValueEquals(other.Protocol)
            && DestinationCidrBlock.ValueEquals(other.DestinationCidrBlock)
            && SourceCidrBlock.ValueEquals(other.SourceCidrBlock)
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
        hash.AddValue(TrafficMirrorFilterRuleId);
        hash.AddValue(TrafficDirection);
        hash.AddValue(RuleNumber);
        hash.AddValue(RuleAction);
        hash.AddValue(DestinationPortRange);
        hash.AddValue(SourcePortRange);
        hash.AddValue(Protocol);
        hash.AddValue(DestinationCidrBlock);
        hash.AddValue(SourceCidrBlock);
        hash.AddValue(Description);
        hash.AddValue(RemoveFields);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

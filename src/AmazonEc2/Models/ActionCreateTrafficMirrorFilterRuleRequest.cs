using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateTrafficMirrorFilterRuleRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateTrafficMirrorFilterRule";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the filter that this rule is associated with.
    /// </summary>
    [JsonPropertyName("TrafficMirrorFilterId")]
    public required string TrafficMirrorFilterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of traffic.
    /// </summary>
    [JsonPropertyName("TrafficDirection")]
    public required TrafficDirectionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi TrafficDirection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of the Traffic Mirror rule. This number must be unique for each Traffic Mirror rule in a given direction. The rules are processed in ascending order by rule number.
    /// </summary>
    [JsonPropertyName("RuleNumber")]
    public required int RuleNumber { get; init; }

    /// <summary>
    /// The action to take on the filtered traffic.
    /// </summary>
    [JsonPropertyName("RuleAction")]
    public required RuleActionAmazonElasticComputeCloudTrafficMirrorFilterRuleApi RuleAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPortRange")]
    public TrafficMirrorPortRangeRequest? DestinationPortRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePortRange")]
    public TrafficMirrorPortRangeRequest? SourcePortRange { get; init; }

    /// <summary>
    /// The protocol, for example UDP, to assign to the Traffic Mirror rule. For information about the protocol value, see Protocol Numbers on the Internet Assigned Numbers Authority (IANA) website.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public int? Protocol { get; init; }

    /// <summary>
    /// The destination CIDR block to assign to the Traffic Mirror rule.
    /// </summary>
    [JsonPropertyName("DestinationCidrBlock")]
    public required string DestinationCidrBlock
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source CIDR block to assign to the Traffic Mirror rule.
    /// </summary>
    [JsonPropertyName("SourceCidrBlock")]
    public required string SourceCidrBlock
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see How to ensure idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Traffic Mirroring tags specifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateTrafficMirrorFilterRuleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TrafficMirrorFilterId.ValueEquals(other.TrafficMirrorFilterId)
            && TrafficDirection.ValueEquals(other.TrafficDirection)
            && RuleNumber.ValueEquals(other.RuleNumber)
            && RuleAction.ValueEquals(other.RuleAction)
            && DestinationPortRange.ValueEquals(other.DestinationPortRange)
            && SourcePortRange.ValueEquals(other.SourcePortRange)
            && Protocol.ValueEquals(other.Protocol)
            && DestinationCidrBlock.ValueEquals(other.DestinationCidrBlock)
            && SourceCidrBlock.ValueEquals(other.SourceCidrBlock)
            && Description.ValueEquals(other.Description)
            && DryRun.ValueEquals(other.DryRun)
            && ClientToken.ValueEquals(other.ClientToken)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TrafficMirrorFilterId);
        hash.AddValue(TrafficDirection);
        hash.AddValue(RuleNumber);
        hash.AddValue(RuleAction);
        hash.AddValue(DestinationPortRange);
        hash.AddValue(SourcePortRange);
        hash.AddValue(Protocol);
        hash.AddValue(DestinationCidrBlock);
        hash.AddValue(SourceCidrBlock);
        hash.AddValue(Description);
        hash.AddValue(DryRun);
        hash.AddValue(ClientToken);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

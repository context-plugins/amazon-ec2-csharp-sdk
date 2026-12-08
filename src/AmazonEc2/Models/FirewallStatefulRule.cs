using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FirewallStatefulRule
{
    /// <summary>
    /// The ARN of the stateful rule group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleGroupArn")]
    public string? RuleGroupArn { get; init; }

    /// <summary>
    /// The source IP addresses, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sources")]
    public IReadOnlyList<string>? Sources { get; init; }

    /// <summary>
    /// The destination IP addresses, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destinations")]
    public IReadOnlyList<string>? Destinations { get; init; }

    /// <summary>
    /// The source ports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePorts")]
    public IReadOnlyList<PortRange>? SourcePorts { get; init; }

    /// <summary>
    /// The destination ports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPorts")]
    public IReadOnlyList<PortRange>? DestinationPorts { get; init; }

    /// <summary>
    /// The protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    /// <summary>
    /// The rule action. The possible values are pass, drop, and alert.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleAction")]
    public string? RuleAction { get; init; }

    /// <summary>
    /// The direction. The possible values are FORWARD and ANY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Direction")]
    public string? Direction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FirewallStatefulRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleGroupArn.ValueEquals(other.RuleGroupArn)
            && Sources.ValueEquals(other.Sources)
            && Destinations.ValueEquals(other.Destinations)
            && SourcePorts.ValueEquals(other.SourcePorts)
            && DestinationPorts.ValueEquals(other.DestinationPorts)
            && Protocol.ValueEquals(other.Protocol)
            && RuleAction.ValueEquals(other.RuleAction)
            && Direction.ValueEquals(other.Direction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleGroupArn);
        hash.AddValue(Sources);
        hash.AddValue(Destinations);
        hash.AddValue(SourcePorts);
        hash.AddValue(DestinationPorts);
        hash.AddValue(Protocol);
        hash.AddValue(RuleAction);
        hash.AddValue(Direction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

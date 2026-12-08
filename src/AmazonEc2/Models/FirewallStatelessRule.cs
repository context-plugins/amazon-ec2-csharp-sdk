using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FirewallStatelessRule
{
    /// <summary>
    /// The ARN of the stateless rule group.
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
    /// The protocols.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocols")]
    public IReadOnlyList<int>? Protocols { get; init; }

    /// <summary>
    /// The rule action. The possible values are pass, drop, and forward_to_site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleAction")]
    public string? RuleAction { get; init; }

    /// <summary>
    /// The rule priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Priority")]
    public int? Priority { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FirewallStatelessRule? other)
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
            && Protocols.ValueEquals(other.Protocols)
            && RuleAction.ValueEquals(other.RuleAction)
            && Priority.ValueEquals(other.Priority)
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
        hash.AddValue(Protocols);
        hash.AddValue(RuleAction);
        hash.AddValue(Priority);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

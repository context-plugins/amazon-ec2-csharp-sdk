using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RuleGroupRuleOptionsPair
{
    /// <summary>
    /// The ARN of the rule group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleGroupArn")]
    public string? RuleGroupArn { get; init; }

    /// <summary>
    /// The rule options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleOptions")]
    public IReadOnlyList<RuleOption>? RuleOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleGroupRuleOptionsPair? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleGroupArn.ValueEquals(other.RuleGroupArn)
            && RuleOptions.ValueEquals(other.RuleOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleGroupArn);
        hash.AddValue(RuleOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

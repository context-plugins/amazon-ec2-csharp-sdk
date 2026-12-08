using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AuthorizeSecurityGroupIngressResult
{
    /// <summary>
    /// Returns true if the request succeeds; otherwise, returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Return")]
    public bool? Return { get; init; }

    /// <summary>
    /// Information about the inbound (ingress) security group rules that were added.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRules")]
    public IReadOnlyList<SecurityGroupRule>? SecurityGroupRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthorizeSecurityGroupIngressResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Return.ValueEquals(other.Return)
            && SecurityGroupRules.ValueEquals(other.SecurityGroupRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Return);
        hash.AddValue(SecurityGroupRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

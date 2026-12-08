using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RevokeSecurityGroupIngressResult
{
    /// <summary>
    /// Returns true if the request succeeds; otherwise, returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Return")]
    public bool? Return { get; init; }

    /// <summary>
    /// The inbound rules that were unknown to the service. In some cases, unknownIpPermissionSet might be in a different format from the request parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnknownIpPermissions")]
    public IReadOnlyList<IpPermission>? UnknownIpPermissions { get; init; }

    /// <summary>
    /// Details about the revoked security group rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RevokedSecurityGroupRules")]
    public IReadOnlyList<RevokedSecurityGroupRule>? RevokedSecurityGroupRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RevokeSecurityGroupIngressResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Return.ValueEquals(other.Return)
            && UnknownIpPermissions.ValueEquals(other.UnknownIpPermissions)
            && RevokedSecurityGroupRules.ValueEquals(other.RevokedSecurityGroupRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Return);
        hash.AddValue(UnknownIpPermissions);
        hash.AddValue(RevokedSecurityGroupRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

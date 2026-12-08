using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamPrefixListResolverRuleRequest
{
    /// <summary>
    /// The type of CIDR selection rule. Valid values include include for selecting CIDRs that match the conditions, and exclude for excluding CIDRs that match the conditions.
    /// </summary>
    [JsonPropertyName("RuleType")]
    public required RuleType RuleType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A fixed list of CIDRs that do not change (like a manual list replicated across Regions).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticCidr")]
    public string? StaticCidr { get; init; }

    /// <summary>
    /// The ID of the IPAM scope from which to select CIDRs. This determines whether to select from public or private IP address space.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamScopeId")]
    public string? IpamScopeId { get; init; }

    /// <summary>
    /// For rules of type ipam-resource-cidr, this is the resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi? ResourceType { get; init; }

    /// <summary>
    /// The conditions that determine which CIDRs are selected by this rule. Conditions specify criteria such as resource type, tags, account IDs, and Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conditions")]
    public IReadOnlyList<IpamPrefixListResolverRuleConditionRequest>? Conditions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamPrefixListResolverRuleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleType.ValueEquals(other.RuleType)
            && StaticCidr.ValueEquals(other.StaticCidr)
            && IpamScopeId.ValueEquals(other.IpamScopeId)
            && ResourceType.ValueEquals(other.ResourceType)
            && Conditions.ValueEquals(other.Conditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleType);
        hash.AddValue(StaticCidr);
        hash.AddValue(IpamScopeId);
        hash.AddValue(ResourceType);
        hash.AddValue(Conditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

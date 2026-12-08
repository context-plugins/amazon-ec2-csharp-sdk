using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyIpamPolicyAllocationRulesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyIpamPolicyAllocationRules";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the IPAM policy whose allocation rules you want to modify.
    /// </summary>
    [JsonPropertyName("IpamPolicyId")]
    public required string IpamPolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locale for which to modify the allocation rules.
    /// </summary>
    [JsonPropertyName("Locale")]
    public required string Locale
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resource type for which to modify the allocation rules. The Amazon Web Services service or resource type that can use IP addresses through IPAM policies. Supported services and resource types include: Elastic IP addresses
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required ResourceTypeRds ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new allocation rules to apply to the IPAM policy. Allocation rules are optional configurations within an IPAM policy that map Amazon Web Services resource types to specific IPAM pools. If no rules are defined, the resource types default to using Amazon-provided IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationRules")]
    public IReadOnlyList<IpamPolicyAllocationRuleRequest>? AllocationRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyIpamPolicyAllocationRulesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && IpamPolicyId.ValueEquals(other.IpamPolicyId)
            && Locale.ValueEquals(other.Locale)
            && ResourceType.ValueEquals(other.ResourceType)
            && AllocationRules.ValueEquals(other.AllocationRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(IpamPolicyId);
        hash.AddValue(Locale);
        hash.AddValue(ResourceType);
        hash.AddValue(AllocationRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

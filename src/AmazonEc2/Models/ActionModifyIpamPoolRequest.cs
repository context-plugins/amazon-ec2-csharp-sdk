using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyIpamPoolRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyIpamPool";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the IPAM pool you want to modify.
    /// </summary>
    [JsonPropertyName("IpamPoolId")]
    public required string IpamPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the IPAM pool you want to modify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// If true, IPAM will continuously look for resources within the CIDR range of this pool and automatically import them as allocations into your IPAM. The CIDRs that will be allocated for these resources must not already be allocated to other resources in order for the import to succeed. IPAM will import a CIDR regardless of its compliance with the pool's allocation rules, so a resource might be imported and subsequently marked as noncompliant. If IPAM discovers multiple CIDRs that overlap, IPAM will import the largest CIDR only. If IPAM discovers multiple CIDRs with matching CIDRs, IPAM will rand
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoImport")]
    public bool? AutoImport { get; init; }

    /// <summary>
    /// The minimum netmask length required for CIDR allocations in this IPAM pool to be compliant. Possible netmask lengths for IPv4 addresses are 0 - 32. Possible netmask lengths for IPv6 addresses are 0 - 128. The minimum netmask length must be less than the maximum netmask length.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationMinNetmaskLength")]
    public int? AllocationMinNetmaskLength { get; init; }

    /// <summary>
    /// The maximum netmask length possible for CIDR allocations in this IPAM pool to be compliant. Possible netmask lengths for IPv4 addresses are 0 - 32. Possible netmask lengths for IPv6 addresses are 0 - 128.The maximum netmask length must be greater than the minimum netmask length.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationMaxNetmaskLength")]
    public int? AllocationMaxNetmaskLength { get; init; }

    /// <summary>
    /// The default netmask length for allocations added to this pool. If, for example, the CIDR assigned to this pool is 10.0.0.0/8 and you enter 16 here, new allocations will default to 10.0.0.0/16.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationDefaultNetmaskLength")]
    public int? AllocationDefaultNetmaskLength { get; init; }

    /// <summary>
    /// Clear the default netmask length allocation rule for this pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClearAllocationDefaultNetmaskLength")]
    public bool? ClearAllocationDefaultNetmaskLength { get; init; }

    /// <summary>
    /// Add tag allocation rules to a pool. For more information about allocation rules, see Create a top-level pool in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddAllocationResourceTags")]
    public IReadOnlyList<RequestIpamResourceTag>? AddAllocationResourceTags { get; init; }

    /// <summary>
    /// Remove tag allocation rules from a pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveAllocationResourceTags")]
    public IReadOnlyList<RequestIpamResourceTag>? RemoveAllocationResourceTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyIpamPoolRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && IpamPoolId.ValueEquals(other.IpamPoolId)
            && Description.ValueEquals(other.Description)
            && AutoImport.ValueEquals(other.AutoImport)
            && AllocationMinNetmaskLength.ValueEquals(other.AllocationMinNetmaskLength)
            && AllocationMaxNetmaskLength.ValueEquals(other.AllocationMaxNetmaskLength)
            && AllocationDefaultNetmaskLength.ValueEquals(other.AllocationDefaultNetmaskLength)
            && ClearAllocationDefaultNetmaskLength.ValueEquals(other.ClearAllocationDefaultNetmaskLength)
            && AddAllocationResourceTags.ValueEquals(other.AddAllocationResourceTags)
            && RemoveAllocationResourceTags.ValueEquals(other.RemoveAllocationResourceTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(IpamPoolId);
        hash.AddValue(Description);
        hash.AddValue(AutoImport);
        hash.AddValue(AllocationMinNetmaskLength);
        hash.AddValue(AllocationMaxNetmaskLength);
        hash.AddValue(AllocationDefaultNetmaskLength);
        hash.AddValue(ClearAllocationDefaultNetmaskLength);
        hash.AddValue(AddAllocationResourceTags);
        hash.AddValue(RemoveAllocationResourceTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

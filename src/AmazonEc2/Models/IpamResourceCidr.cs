using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamResourceCidr
{
    /// <summary>
    /// The IPAM ID for an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamId")]
    public string? IpamId { get; init; }

    /// <summary>
    /// The scope ID for an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamScopeId")]
    public string? IpamScopeId { get; init; }

    /// <summary>
    /// The pool ID for an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPoolId")]
    public string? IpamPoolId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region for an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceRegion")]
    public string? ResourceRegion { get; init; }

    /// <summary>
    /// The Amazon Web Services account number of the owner of an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceOwnerId")]
    public string? ResourceOwnerId { get; init; }

    /// <summary>
    /// The ID of an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The name of an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceName")]
    public string? ResourceName { get; init; }

    /// <summary>
    /// The CIDR for an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCidr")]
    public string? ResourceCidr { get; init; }

    /// <summary>
    /// The type of IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public ResourceTypeIpamResourceCidr? ResourceType { get; init; }

    /// <summary>
    /// The tags for an IPAM resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTags")]
    public IReadOnlyList<IpamResourceTag>? ResourceTags { get; init; }

    /// <summary>
    /// The percentage of IP address space in use. To convert the decimal to a percentage, multiply the decimal by 100. Note the following: For resources that are VPCs, this is the percentage of IP address space in the VPC that's taken up by subnet CIDRs. For resources that are subnets, if the subnet has an IPv4 CIDR provisioned to it, this is the percentage of IPv4 address space in the subnet that's in use. If the subnet has an IPv6 CIDR provisioned to it, the percentage of IPv6 address space in use is not represented. The percentage of IPv6 address space in use cannot currently be calculated. For re
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpUsage")]
    public double? IpUsage { get; init; }

    /// <summary>
    /// The compliance status of the IPAM resource. For more information on compliance statuses, see Monitor CIDR usage by resource in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComplianceStatus")]
    public ComplianceStatus? ComplianceStatus { get; init; }

    /// <summary>
    /// The management state of the resource. For more information about management states, see Monitor CIDR usage by resource in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagementState")]
    public ManagementState? ManagementState { get; init; }

    /// <summary>
    /// The overlap status of an IPAM resource. The overlap status tells you if the CIDR for a resource overlaps with another CIDR in the scope. For more information on overlap statuses, see Monitor CIDR usage by resource in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverlapStatus")]
    public OverlapStatus? OverlapStatus { get; init; }

    /// <summary>
    /// The ID of a VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The Availability Zone ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamResourceCidr? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpamId.ValueEquals(other.IpamId)
            && IpamScopeId.ValueEquals(other.IpamScopeId)
            && IpamPoolId.ValueEquals(other.IpamPoolId)
            && ResourceRegion.ValueEquals(other.ResourceRegion)
            && ResourceOwnerId.ValueEquals(other.ResourceOwnerId)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceName.ValueEquals(other.ResourceName)
            && ResourceCidr.ValueEquals(other.ResourceCidr)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceTags.ValueEquals(other.ResourceTags)
            && IpUsage.ValueEquals(other.IpUsage)
            && ComplianceStatus.ValueEquals(other.ComplianceStatus)
            && ManagementState.ValueEquals(other.ManagementState)
            && OverlapStatus.ValueEquals(other.OverlapStatus)
            && VpcId.ValueEquals(other.VpcId)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpamId);
        hash.AddValue(IpamScopeId);
        hash.AddValue(IpamPoolId);
        hash.AddValue(ResourceRegion);
        hash.AddValue(ResourceOwnerId);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceName);
        hash.AddValue(ResourceCidr);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceTags);
        hash.AddValue(IpUsage);
        hash.AddValue(ComplianceStatus);
        hash.AddValue(ManagementState);
        hash.AddValue(OverlapStatus);
        hash.AddValue(VpcId);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamDiscoveredResourceCidr
{
    /// <summary>
    /// The resource discovery ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryId")]
    public string? IpamResourceDiscoveryId { get; init; }

    /// <summary>
    /// The resource Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceRegion")]
    public string? ResourceRegion { get; init; }

    /// <summary>
    /// The resource ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The resource owner ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceOwnerId")]
    public string? ResourceOwnerId { get; init; }

    /// <summary>
    /// The resource CIDR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceCidr")]
    public string? ResourceCidr { get; init; }

    /// <summary>
    /// The source that allocated the IP address space. byoip or amazon indicates public IP address space allocated by Amazon or space that you have allocated with Bring your own IP (BYOIP). none indicates private space.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpSource")]
    public IpSource? IpSource { get; init; }

    /// <summary>
    /// The resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public ResourceTypeEip? ResourceType { get; init; }

    /// <summary>
    /// The resource tags.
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
    /// The VPC ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The subnet ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// For elastic network interfaces, this is the status of whether or not the elastic network interface is attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceAttachmentStatus")]
    public NetworkInterfaceAttachmentStatus? NetworkInterfaceAttachmentStatus { get; init; }

    /// <summary>
    /// The last successful resource discovery time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleTime")]
    public DateTimeOffset? SampleTime { get; init; }

    /// <summary>
    /// The Availability Zone ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamDiscoveredResourceCidr? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpamResourceDiscoveryId.ValueEquals(other.IpamResourceDiscoveryId)
            && ResourceRegion.ValueEquals(other.ResourceRegion)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceOwnerId.ValueEquals(other.ResourceOwnerId)
            && ResourceCidr.ValueEquals(other.ResourceCidr)
            && IpSource.ValueEquals(other.IpSource)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceTags.ValueEquals(other.ResourceTags)
            && IpUsage.ValueEquals(other.IpUsage)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetId.ValueEquals(other.SubnetId)
            && NetworkInterfaceAttachmentStatus.ValueEquals(other.NetworkInterfaceAttachmentStatus)
            && SampleTime.ValueEquals(other.SampleTime)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpamResourceDiscoveryId);
        hash.AddValue(ResourceRegion);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceOwnerId);
        hash.AddValue(ResourceCidr);
        hash.AddValue(IpSource);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceTags);
        hash.AddValue(IpUsage);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetId);
        hash.AddValue(NetworkInterfaceAttachmentStatus);
        hash.AddValue(SampleTime);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamDiscoveredPublicAddress
{
    /// <summary>
    /// The resource discovery ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryId")]
    public string? IpamResourceDiscoveryId { get; init; }

    /// <summary>
    /// The Region of the resource the IP address is assigned to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressRegion")]
    public string? AddressRegion { get; init; }

    /// <summary>
    /// The IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// The ID of the owner of the resource the IP address is assigned to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressOwnerId")]
    public string? AddressOwnerId { get; init; }

    /// <summary>
    /// The allocation ID of the resource the IP address is assigned to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressAllocationId")]
    public string? AddressAllocationId { get; init; }

    /// <summary>
    /// The association status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationStatus")]
    public AssociationStatusAmazonElasticComputeCloudOperationsApi? AssociationStatus { get; init; }

    /// <summary>
    /// The IP address type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressType")]
    public AddressType? AddressType { get; init; }

    /// <summary>
    /// The Amazon Web Services service associated with the IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Service")]
    public Service? Service { get; init; }

    /// <summary>
    /// The resource ARN or ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceResource")]
    public string? ServiceResource { get; init; }

    /// <summary>
    /// The ID of the VPC that the resource with the assigned IP address is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the subnet that the resource with the assigned IP address is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the public IPv4 pool that the resource with the assigned IP address is from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpv4PoolId")]
    public string? PublicIpv4PoolId { get; init; }

    /// <summary>
    /// The network interface ID of the resource with the assigned IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The description of the network interface that IP address is assigned to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceDescription")]
    public string? NetworkInterfaceDescription { get; init; }

    /// <summary>
    /// The instance ID of the instance the assigned IP address is assigned to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IpamPublicAddressTags? Tags { get; init; }

    /// <summary>
    /// The Availability Zone (AZ) or Local Zone (LZ) network border group that the resource that the IP address is assigned to is in. Defaults to an AZ network border group. For more information on available Local Zones, see Local Zone availability in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    /// <summary>
    /// Security groups associated with the resource that the IP address is assigned to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<IpamPublicAddressSecurityGroup>? SecurityGroups { get; init; }

    /// <summary>
    /// The last successful resource discovery time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleTime")]
    public DateTimeOffset? SampleTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamDiscoveredPublicAddress? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpamResourceDiscoveryId.ValueEquals(other.IpamResourceDiscoveryId)
            && AddressRegion.ValueEquals(other.AddressRegion)
            && Address.ValueEquals(other.Address)
            && AddressOwnerId.ValueEquals(other.AddressOwnerId)
            && AddressAllocationId.ValueEquals(other.AddressAllocationId)
            && AssociationStatus.ValueEquals(other.AssociationStatus)
            && AddressType.ValueEquals(other.AddressType)
            && Service.ValueEquals(other.Service)
            && ServiceResource.ValueEquals(other.ServiceResource)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetId.ValueEquals(other.SubnetId)
            && PublicIpv4PoolId.ValueEquals(other.PublicIpv4PoolId)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && NetworkInterfaceDescription.ValueEquals(other.NetworkInterfaceDescription)
            && InstanceId.ValueEquals(other.InstanceId)
            && Tags.ValueEquals(other.Tags)
            && NetworkBorderGroup.ValueEquals(other.NetworkBorderGroup)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && SampleTime.ValueEquals(other.SampleTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpamResourceDiscoveryId);
        hash.AddValue(AddressRegion);
        hash.AddValue(Address);
        hash.AddValue(AddressOwnerId);
        hash.AddValue(AddressAllocationId);
        hash.AddValue(AssociationStatus);
        hash.AddValue(AddressType);
        hash.AddValue(Service);
        hash.AddValue(ServiceResource);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetId);
        hash.AddValue(PublicIpv4PoolId);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(NetworkInterfaceDescription);
        hash.AddValue(InstanceId);
        hash.AddValue(Tags);
        hash.AddValue(NetworkBorderGroup);
        hash.AddValue(SecurityGroups);
        hash.AddValue(SampleTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Address
{
    /// <summary>
    /// The ID representing the allocation of the address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationId")]
    public string? AllocationId { get; init; }

    /// <summary>
    /// The ID representing the association of the address with an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationId")]
    public string? AssociationId { get; init; }

    /// <summary>
    /// The network (vpc).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Domain")]
    public Domain? Domain { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceOwnerId")]
    public string? NetworkInterfaceOwnerId { get; init; }

    /// <summary>
    /// The private IP address associated with the Elastic IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    /// <summary>
    /// Any tags assigned to the Elastic IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of an address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpv4Pool")]
    public string? PublicIpv4Pool { get; init; }

    /// <summary>
    /// The name of the unique set of Availability Zones, Local Zones, or Wavelength Zones from which Amazon Web Services advertises IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    /// <summary>
    /// The customer-owned IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIp")]
    public string? CustomerOwnedIp { get; init; }

    /// <summary>
    /// The ID of the customer-owned address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIpv4Pool")]
    public string? CustomerOwnedIpv4Pool { get; init; }

    /// <summary>
    /// The carrier IP address associated. This option is only available for network interfaces which reside in a subnet in a Wavelength Zone (for example an EC2 instance).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CarrierIp")]
    public string? CarrierIp { get; init; }

    /// <summary>
    /// The ID of the subnet where the IP address is allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The service that manages the elastic IP address. The only option supported today is alb.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceManaged")]
    public ServiceManaged? ServiceManaged { get; init; }

    /// <summary>
    /// The ID of the instance that the address is associated with (if any).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The Elastic IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIp")]
    public string? PublicIp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Address? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllocationId.ValueEquals(other.AllocationId)
            && AssociationId.ValueEquals(other.AssociationId)
            && Domain.ValueEquals(other.Domain)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && NetworkInterfaceOwnerId.ValueEquals(other.NetworkInterfaceOwnerId)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && Tags.ValueEquals(other.Tags)
            && PublicIpv4Pool.ValueEquals(other.PublicIpv4Pool)
            && NetworkBorderGroup.ValueEquals(other.NetworkBorderGroup)
            && CustomerOwnedIp.ValueEquals(other.CustomerOwnedIp)
            && CustomerOwnedIpv4Pool.ValueEquals(other.CustomerOwnedIpv4Pool)
            && CarrierIp.ValueEquals(other.CarrierIp)
            && SubnetId.ValueEquals(other.SubnetId)
            && ServiceManaged.ValueEquals(other.ServiceManaged)
            && InstanceId.ValueEquals(other.InstanceId)
            && PublicIp.ValueEquals(other.PublicIp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllocationId);
        hash.AddValue(AssociationId);
        hash.AddValue(Domain);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(NetworkInterfaceOwnerId);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(Tags);
        hash.AddValue(PublicIpv4Pool);
        hash.AddValue(NetworkBorderGroup);
        hash.AddValue(CustomerOwnedIp);
        hash.AddValue(CustomerOwnedIpv4Pool);
        hash.AddValue(CarrierIp);
        hash.AddValue(SubnetId);
        hash.AddValue(ServiceManaged);
        hash.AddValue(InstanceId);
        hash.AddValue(PublicIp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

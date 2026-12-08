using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record LaunchTemplateInstanceNetworkInterfaceSpecification
{
    /// <summary>
    /// Indicates whether to associate a Carrier IP address with eth0 for a new network interface. Use this option when you launch an instance in a Wavelength Zone and want to associate a Carrier IP address with the network interface. For more information about Carrier IP addresses, see Carrier IP address in the Wavelength Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociateCarrierIpAddress")]
    public bool? AssociateCarrierIpAddress { get; init; }

    /// <summary>
    /// Indicates whether to associate a public IPv4 address with eth0 for a new network interface. Amazon Web Services charges for all public IPv4 addresses, including public IPv4 addresses associated with running instances and Elastic IP addresses. For more information, see the Public IPv4 Address tab on the Amazon VPC pricing page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatePublicIpAddress")]
    public bool? AssociatePublicIpAddress { get; init; }

    /// <summary>
    /// Indicates whether the network interface is deleted when the instance is terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteOnTermination")]
    public bool? DeleteOnTermination { get; init; }

    /// <summary>
    /// A description for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The device index for the network interface attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceIndex")]
    public int? DeviceIndex { get; init; }

    /// <summary>
    /// The IDs of one or more security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    /// <summary>
    /// The type of network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceType")]
    public string? InterfaceType { get; init; }

    /// <summary>
    /// The number of IPv6 addresses for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6AddressCount")]
    public int? Ipv6AddressCount { get; init; }

    /// <summary>
    /// The IPv6 addresses for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Addresses")]
    public IReadOnlyList<InstanceIpv6Address>? Ipv6Addresses { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The primary private IPv4 address of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    /// <summary>
    /// One or more private IPv4 addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<PrivateIpAddressSpecification>? PrivateIpAddresses { get; init; }

    /// <summary>
    /// The number of secondary private IPv4 addresses for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryPrivateIpAddressCount")]
    public int? SecondaryPrivateIpAddressCount { get; init; }

    /// <summary>
    /// The ID of the subnet for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The index of the network card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkCardIndex")]
    public int? NetworkCardIndex { get; init; }

    /// <summary>
    /// One or more IPv4 prefixes assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<Ipv4PrefixSpecificationResponse>? Ipv4Prefixes { get; init; }

    /// <summary>
    /// The number of IPv4 prefixes that Amazon Web Services automatically assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4PrefixCount")]
    public int? Ipv4PrefixCount { get; init; }

    /// <summary>
    /// One or more IPv6 prefixes assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Prefixes")]
    public IReadOnlyList<Ipv6PrefixSpecificationResponse>? Ipv6Prefixes { get; init; }

    /// <summary>
    /// The number of IPv6 prefixes that Amazon Web Services automatically assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6PrefixCount")]
    public int? Ipv6PrefixCount { get; init; }

    /// <summary>
    /// The primary IPv6 address of the network interface. When you enable an IPv6 GUA address to be a primary IPv6, the first IPv6 GUA will be made the primary IPv6 address until the instance is terminated or the network interface is detached. For more information about primary IPv6 addresses, see RunInstances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryIpv6")]
    public bool? PrimaryIpv6 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdSpecification")]
    public LaunchTemplateEnaSrdSpecification? EnaSrdSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTrackingSpecification")]
    public ConnectionTrackingSpecification? ConnectionTrackingSpecification { get; init; }

    /// <summary>
    /// The number of ENA queues created with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaQueueCount")]
    public int? EnaQueueCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LaunchTemplateInstanceNetworkInterfaceSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociateCarrierIpAddress.ValueEquals(other.AssociateCarrierIpAddress)
            && AssociatePublicIpAddress.ValueEquals(other.AssociatePublicIpAddress)
            && DeleteOnTermination.ValueEquals(other.DeleteOnTermination)
            && Description.ValueEquals(other.Description)
            && DeviceIndex.ValueEquals(other.DeviceIndex)
            && Groups.ValueEquals(other.Groups)
            && InterfaceType.ValueEquals(other.InterfaceType)
            && Ipv6AddressCount.ValueEquals(other.Ipv6AddressCount)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && SecondaryPrivateIpAddressCount.ValueEquals(other.SecondaryPrivateIpAddressCount)
            && SubnetId.ValueEquals(other.SubnetId)
            && NetworkCardIndex.ValueEquals(other.NetworkCardIndex)
            && Ipv4Prefixes.ValueEquals(other.Ipv4Prefixes)
            && Ipv4PrefixCount.ValueEquals(other.Ipv4PrefixCount)
            && Ipv6Prefixes.ValueEquals(other.Ipv6Prefixes)
            && Ipv6PrefixCount.ValueEquals(other.Ipv6PrefixCount)
            && PrimaryIpv6.ValueEquals(other.PrimaryIpv6)
            && EnaSrdSpecification.ValueEquals(other.EnaSrdSpecification)
            && ConnectionTrackingSpecification.ValueEquals(other.ConnectionTrackingSpecification)
            && EnaQueueCount.ValueEquals(other.EnaQueueCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssociateCarrierIpAddress);
        hash.AddValue(AssociatePublicIpAddress);
        hash.AddValue(DeleteOnTermination);
        hash.AddValue(Description);
        hash.AddValue(DeviceIndex);
        hash.AddValue(Groups);
        hash.AddValue(InterfaceType);
        hash.AddValue(Ipv6AddressCount);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(SecondaryPrivateIpAddressCount);
        hash.AddValue(SubnetId);
        hash.AddValue(NetworkCardIndex);
        hash.AddValue(Ipv4Prefixes);
        hash.AddValue(Ipv4PrefixCount);
        hash.AddValue(Ipv6Prefixes);
        hash.AddValue(Ipv6PrefixCount);
        hash.AddValue(PrimaryIpv6);
        hash.AddValue(EnaSrdSpecification);
        hash.AddValue(ConnectionTrackingSpecification);
        hash.AddValue(EnaQueueCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

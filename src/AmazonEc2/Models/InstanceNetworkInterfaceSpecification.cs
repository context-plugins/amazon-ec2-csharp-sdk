using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceNetworkInterfaceSpecification
{
    /// <summary>
    /// Indicates whether to assign a public IPv4 address to an instance you launch in a VPC. The public IP address can only be assigned to a network interface for eth0, and can only be assigned to a new network interface, not an existing one. You cannot specify more than one network interface in the request. If launching into a default subnet, the default value is true. Amazon Web Services charges for all public IPv4 addresses, including public IPv4 addresses associated with running instances and Elastic IP addresses. For more information, see the Public IPv4 Address tab on the Amazon VPC pricing pag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatePublicIpAddress")]
    public bool? AssociatePublicIpAddress { get; init; }

    /// <summary>
    /// If set to true, the interface is deleted when the instance is terminated. You can specify true only if creating a new network interface when launching an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteOnTermination")]
    public bool? DeleteOnTermination { get; init; }

    /// <summary>
    /// The description of the network interface. Applies only if creating a network interface when launching an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The position of the network interface in the attachment order. A primary network interface has a device index of 0. If you specify a network interface when launching an instance, you must specify the device index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceIndex")]
    public int? DeviceIndex { get; init; }

    /// <summary>
    /// The IDs of the security groups for the network interface. Applies only if creating a network interface when launching an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    /// <summary>
    /// A number of IPv6 addresses to assign to the network interface. Amazon EC2 chooses the IPv6 addresses from the range of the subnet. You cannot specify this option and the option to assign specific IPv6 addresses in the same request. You can specify this option if you've specified a minimum number of instances to launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6AddressCount")]
    public int? Ipv6AddressCount { get; init; }

    /// <summary>
    /// The IPv6 addresses to assign to the network interface. You cannot specify this option and the option to assign a number of IPv6 addresses in the same request. You cannot specify this option if you've specified a minimum number of instances to launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Addresses")]
    public IReadOnlyList<InstanceIpv6Address>? Ipv6Addresses { get; init; }

    /// <summary>
    /// The ID of the network interface. If you are creating a Spot Fleet, omit this parameter because you can’t specify a network interface ID in a launch specification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The private IPv4 address of the network interface. Applies only if creating a network interface when launching an instance. You cannot specify this option if you're launching more than one instance in a RunInstances request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    /// <summary>
    /// The private IPv4 addresses to assign to the network interface. Only one private IPv4 address can be designated as primary. You cannot specify this option if you're launching more than one instance in a RunInstances request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<PrivateIpAddressSpecification>? PrivateIpAddresses { get; init; }

    /// <summary>
    /// The number of secondary private IPv4 addresses. You can’t specify this parameter and also specify a secondary private IP address using the PrivateIpAddress parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryPrivateIpAddressCount")]
    public int? SecondaryPrivateIpAddressCount { get; init; }

    /// <summary>
    /// The ID of the subnet associated with the network interface. Applies only if creating a network interface when launching an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// Indicates whether to assign a carrier IP address to the network interface. You can only assign a carrier IP address to a network interface that is in a subnet in a Wavelength Zone. For more information about carrier IP addresses, see Carrier IP address in the Amazon Web Services Wavelength Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociateCarrierIpAddress")]
    public bool? AssociateCarrierIpAddress { get; init; }

    /// <summary>
    /// The type of network interface. If you specify efa-only, do not assign any IP addresses to the network interface. EFA-only network interfaces do not support IP addresses. Valid values: interface | efa | efa-only
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceType")]
    public string? InterfaceType { get; init; }

    /// <summary>
    /// The index of the network card. Some instance types support multiple network cards. The primary network interface must be assigned to network card index 0. The default is network card index 0. If you are using RequestSpotInstances to create Spot Instances, omit this parameter because you can’t specify the network card index when using this API. To specify the network card index, use RunInstances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkCardIndex")]
    public int? NetworkCardIndex { get; init; }

    /// <summary>
    /// The IPv4 delegated prefixes to be assigned to the network interface. You cannot use this option if you use the Ipv4PrefixCount option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<Ipv4PrefixSpecificationRequest>? Ipv4Prefixes { get; init; }

    /// <summary>
    /// The number of IPv4 delegated prefixes to be automatically assigned to the network interface. You cannot use this option if you use the Ipv4Prefix option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4PrefixCount")]
    public int? Ipv4PrefixCount { get; init; }

    /// <summary>
    /// The IPv6 delegated prefixes to be assigned to the network interface. You cannot use this option if you use the Ipv6PrefixCount option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Prefixes")]
    public IReadOnlyList<Ipv6PrefixSpecificationRequest>? Ipv6Prefixes { get; init; }

    /// <summary>
    /// The number of IPv6 delegated prefixes to be automatically assigned to the network interface. You cannot use this option if you use the Ipv6Prefix option.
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
    public EnaSrdSpecificationRequest? EnaSrdSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTrackingSpecification")]
    public ConnectionTrackingSpecificationRequest? ConnectionTrackingSpecification { get; init; }

    /// <summary>
    /// The number of ENA queues to be created with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaQueueCount")]
    public int? EnaQueueCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceNetworkInterfaceSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociatePublicIpAddress.ValueEquals(other.AssociatePublicIpAddress)
            && DeleteOnTermination.ValueEquals(other.DeleteOnTermination)
            && Description.ValueEquals(other.Description)
            && DeviceIndex.ValueEquals(other.DeviceIndex)
            && Groups.ValueEquals(other.Groups)
            && Ipv6AddressCount.ValueEquals(other.Ipv6AddressCount)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && SecondaryPrivateIpAddressCount.ValueEquals(other.SecondaryPrivateIpAddressCount)
            && SubnetId.ValueEquals(other.SubnetId)
            && AssociateCarrierIpAddress.ValueEquals(other.AssociateCarrierIpAddress)
            && InterfaceType.ValueEquals(other.InterfaceType)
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
        hash.AddValue(AssociatePublicIpAddress);
        hash.AddValue(DeleteOnTermination);
        hash.AddValue(Description);
        hash.AddValue(DeviceIndex);
        hash.AddValue(Groups);
        hash.AddValue(Ipv6AddressCount);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(SecondaryPrivateIpAddressCount);
        hash.AddValue(SubnetId);
        hash.AddValue(AssociateCarrierIpAddress);
        hash.AddValue(InterfaceType);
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

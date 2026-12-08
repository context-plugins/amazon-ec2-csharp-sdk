using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NetworkInterface
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Association")]
    public NetworkInterfaceAssociation? Association { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachment")]
    public NetworkInterfaceAttachment? Attachment { get; init; }

    /// <summary>
    /// The Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTrackingConfiguration")]
    public ConnectionTrackingConfiguration? ConnectionTrackingConfiguration { get; init; }

    /// <summary>
    /// A description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Any security groups for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<GroupIdentifier>? Groups { get; init; }

    /// <summary>
    /// The type of network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceType")]
    public InterfaceTypeNetworkInterface? InterfaceType { get; init; }

    /// <summary>
    /// The IPv6 addresses associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Addresses")]
    public IReadOnlyList<NetworkInterfaceIpv6Address>? Ipv6Addresses { get; init; }

    /// <summary>
    /// The MAC address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacAddress")]
    public string? MacAddress { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the owner of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The private hostname. For more information, see EC2 instance hostnames, DNS names, and domains in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

    /// <summary>
    /// A public hostname. For more information, see EC2 instance hostnames, DNS names, and domains in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDnsName")]
    public string? PublicDnsName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpDnsNameOptions")]
    public PublicIpDnsNameOptions? PublicIpDnsNameOptions { get; init; }

    /// <summary>
    /// The IPv4 address of the network interface within the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    /// <summary>
    /// The private IPv4 addresses associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<NetworkInterfacePrivateIpAddress>? PrivateIpAddresses { get; init; }

    /// <summary>
    /// The IPv4 prefixes that are assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<Ipv4PrefixSpecification>? Ipv4Prefixes { get; init; }

    /// <summary>
    /// The IPv6 prefixes that are assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Prefixes")]
    public IReadOnlyList<Ipv6PrefixSpecification>? Ipv6Prefixes { get; init; }

    /// <summary>
    /// The alias or Amazon Web Services account ID of the principal or service that created the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterId")]
    public string? RequesterId { get; init; }

    /// <summary>
    /// Indicates whether the network interface is being managed by Amazon Web Services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterManaged")]
    public bool? RequesterManaged { get; init; }

    /// <summary>
    /// Indicates whether source/destination checking is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDestCheck")]
    public bool? SourceDestCheck { get; init; }

    /// <summary>
    /// The status of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusNetworkInterface? Status { get; init; }

    /// <summary>
    /// The ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// Any tags assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSet")]
    public IReadOnlyList<Tag>? TagSet { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Indicates whether a network interface with an IPv6 address is unreachable from the public internet. If the value is true, inbound traffic from the internet is dropped and you cannot assign an elastic IP address to the network interface. The network interface is reachable from peered VPCs and resources connected through a transit gateway, including on-premises networks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DenyAllIgwTraffic")]
    public bool? DenyAllIgwTraffic { get; init; }

    /// <summary>
    /// Indicates whether this is an IPv6 only network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Native")]
    public bool? Ipv6Native { get; init; }

    /// <summary>
    /// The IPv6 globally unique address associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Address")]
    public string? Ipv6Address { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    /// <summary>
    /// The subnets associated with this network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedSubnets")]
    public IReadOnlyList<string>? AssociatedSubnets { get; init; }

    /// <summary>
    /// The ID of the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Association.ValueEquals(other.Association)
            && Attachment.ValueEquals(other.Attachment)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && ConnectionTrackingConfiguration.ValueEquals(other.ConnectionTrackingConfiguration)
            && Description.ValueEquals(other.Description)
            && Groups.ValueEquals(other.Groups)
            && InterfaceType.ValueEquals(other.InterfaceType)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && MacAddress.ValueEquals(other.MacAddress)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && PublicDnsName.ValueEquals(other.PublicDnsName)
            && PublicIpDnsNameOptions.ValueEquals(other.PublicIpDnsNameOptions)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && Ipv4Prefixes.ValueEquals(other.Ipv4Prefixes)
            && Ipv6Prefixes.ValueEquals(other.Ipv6Prefixes)
            && RequesterId.ValueEquals(other.RequesterId)
            && RequesterManaged.ValueEquals(other.RequesterManaged)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && Status.ValueEquals(other.Status)
            && SubnetId.ValueEquals(other.SubnetId)
            && TagSet.ValueEquals(other.TagSet)
            && VpcId.ValueEquals(other.VpcId)
            && DenyAllIgwTraffic.ValueEquals(other.DenyAllIgwTraffic)
            && Ipv6Native.ValueEquals(other.Ipv6Native)
            && Ipv6Address.ValueEquals(other.Ipv6Address)
            && Operator.ValueEquals(other.Operator)
            && AssociatedSubnets.ValueEquals(other.AssociatedSubnets)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Association);
        hash.AddValue(Attachment);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(ConnectionTrackingConfiguration);
        hash.AddValue(Description);
        hash.AddValue(Groups);
        hash.AddValue(InterfaceType);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(MacAddress);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(OutpostArn);
        hash.AddValue(OwnerId);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(PublicDnsName);
        hash.AddValue(PublicIpDnsNameOptions);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(Ipv4Prefixes);
        hash.AddValue(Ipv6Prefixes);
        hash.AddValue(RequesterId);
        hash.AddValue(RequesterManaged);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(Status);
        hash.AddValue(SubnetId);
        hash.AddValue(TagSet);
        hash.AddValue(VpcId);
        hash.AddValue(DenyAllIgwTraffic);
        hash.AddValue(Ipv6Native);
        hash.AddValue(Ipv6Address);
        hash.AddValue(Operator);
        hash.AddValue(AssociatedSubnets);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

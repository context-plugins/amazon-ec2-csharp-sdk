using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Subnet
{
    /// <summary>
    /// The AZ ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// Indicates the device position for local network interfaces in this subnet. For example, 1 indicates local network interfaces in this subnet are the secondary network interface (eth1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableLniAtDeviceIndex")]
    public int? EnableLniAtDeviceIndex { get; init; }

    /// <summary>
    /// Indicates whether a network interface created in this subnet (including a network interface created by RunInstances) receives a customer-owned IPv4 address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MapCustomerOwnedIpOnLaunch")]
    public bool? MapCustomerOwnedIpOnLaunch { get; init; }

    /// <summary>
    /// The customer-owned IPv4 address pool associated with the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIpv4Pool")]
    public string? CustomerOwnedIpv4Pool { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// Indicates whether a network interface created in this subnet (including a network interface created by RunInstances) receives an IPv6 address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignIpv6AddressOnCreation")]
    public bool? AssignIpv6AddressOnCreation { get; init; }

    /// <summary>
    /// Information about the IPv6 CIDR blocks associated with the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlockAssociationSet")]
    public IReadOnlyList<SubnetIpv6CidrBlockAssociation>? Ipv6CidrBlockAssociationSet { get; init; }

    /// <summary>
    /// Any tags assigned to the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetArn")]
    public string? SubnetArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// Indicates whether DNS queries made to the Amazon-provided DNS Resolver in this subnet should return synthetic IPv6 addresses for IPv4-only destinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableDns64")]
    public bool? EnableDns64 { get; init; }

    /// <summary>
    /// Indicates whether this is an IPv6 only subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Native")]
    public bool? Ipv6Native { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNameOptionsOnLaunch")]
    public PrivateDnsNameOptionsOnLaunch? PrivateDnsNameOptionsOnLaunch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockPublicAccessStates")]
    public BlockPublicAccessStates? BlockPublicAccessStates { get; init; }

    /// <summary>
    /// Indicates if this is a subnet used with Amazon Elastic VMware Service (EVS). Possible values are Elastic VMware Service or no value. For more information about Amazon EVS, see Amazon Elastic VMware Service API Reference .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The current state of the subnet. failed: The underlying infrastructure to support the subnet failed to provision as expected. failed-insufficient-capacity: The underlying infrastructure to support the subnet failed to provision due to a shortage of EC2 instance capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateSubnet? State { get; init; }

    /// <summary>
    /// The ID of the VPC the subnet is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The IPv4 CIDR block assigned to the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The number of unused private IPv4 addresses in the subnet. The IPv4 addresses for any stopped instances are considered unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableIpAddressCount")]
    public int? AvailableIpAddressCount { get; init; }

    /// <summary>
    /// The Availability Zone of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Indicates whether this is the default subnet for the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultForAz")]
    public bool? DefaultForAz { get; init; }

    /// <summary>
    /// Indicates whether instances launched in this subnet receive a public IPv4 address. Amazon Web Services charges for all public IPv4 addresses, including public IPv4 addresses associated with running instances and Elastic IP addresses. For more information, see the Public IPv4 Address tab on the Amazon VPC pricing page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MapPublicIpOnLaunch")]
    public bool? MapPublicIpOnLaunch { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Subnet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && EnableLniAtDeviceIndex.ValueEquals(other.EnableLniAtDeviceIndex)
            && MapCustomerOwnedIpOnLaunch.ValueEquals(other.MapCustomerOwnedIpOnLaunch)
            && CustomerOwnedIpv4Pool.ValueEquals(other.CustomerOwnedIpv4Pool)
            && OwnerId.ValueEquals(other.OwnerId)
            && AssignIpv6AddressOnCreation.ValueEquals(other.AssignIpv6AddressOnCreation)
            && Ipv6CidrBlockAssociationSet.ValueEquals(other.Ipv6CidrBlockAssociationSet)
            && Tags.ValueEquals(other.Tags)
            && SubnetArn.ValueEquals(other.SubnetArn)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && EnableDns64.ValueEquals(other.EnableDns64)
            && Ipv6Native.ValueEquals(other.Ipv6Native)
            && PrivateDnsNameOptionsOnLaunch.ValueEquals(other.PrivateDnsNameOptionsOnLaunch)
            && BlockPublicAccessStates.ValueEquals(other.BlockPublicAccessStates)
            && Type.ValueEquals(other.Type)
            && SubnetId.ValueEquals(other.SubnetId)
            && State.ValueEquals(other.State)
            && VpcId.ValueEquals(other.VpcId)
            && CidrBlock.ValueEquals(other.CidrBlock)
            && AvailableIpAddressCount.ValueEquals(other.AvailableIpAddressCount)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && DefaultForAz.ValueEquals(other.DefaultForAz)
            && MapPublicIpOnLaunch.ValueEquals(other.MapPublicIpOnLaunch)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(EnableLniAtDeviceIndex);
        hash.AddValue(MapCustomerOwnedIpOnLaunch);
        hash.AddValue(CustomerOwnedIpv4Pool);
        hash.AddValue(OwnerId);
        hash.AddValue(AssignIpv6AddressOnCreation);
        hash.AddValue(Ipv6CidrBlockAssociationSet);
        hash.AddValue(Tags);
        hash.AddValue(SubnetArn);
        hash.AddValue(OutpostArn);
        hash.AddValue(EnableDns64);
        hash.AddValue(Ipv6Native);
        hash.AddValue(PrivateDnsNameOptionsOnLaunch);
        hash.AddValue(BlockPublicAccessStates);
        hash.AddValue(Type);
        hash.AddValue(SubnetId);
        hash.AddValue(State);
        hash.AddValue(VpcId);
        hash.AddValue(CidrBlock);
        hash.AddValue(AvailableIpAddressCount);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(DefaultForAz);
        hash.AddValue(MapPublicIpOnLaunch);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

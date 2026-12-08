using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceNetworkInterface
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Association")]
    public InstanceNetworkInterfaceAssociation? Association { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachment")]
    public InstanceNetworkInterfaceAttachment? Attachment { get; init; }

    /// <summary>
    /// The description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<GroupIdentifier>? Groups { get; init; }

    /// <summary>
    /// The IPv6 addresses associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Addresses")]
    public IReadOnlyList<InstanceIpv6Address>? Ipv6Addresses { get; init; }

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
    /// The ID of the Amazon Web Services account that created the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The private DNS name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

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
    public IReadOnlyList<InstancePrivateIpAddress>? PrivateIpAddresses { get; init; }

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
    public StatusInstanceNetworkInterface? Status { get; init; }

    /// <summary>
    /// The ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The type of network interface. Valid values: interface | efa | efa-only | evs | trunk
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceType")]
    public string? InterfaceType { get; init; }

    /// <summary>
    /// The IPv4 delegated prefixes that are assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<InstanceIpv4Prefix>? Ipv4Prefixes { get; init; }

    /// <summary>
    /// The IPv6 delegated prefixes that are assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Prefixes")]
    public IReadOnlyList<InstanceIpv6Prefix>? Ipv6Prefixes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTrackingConfiguration")]
    public ConnectionTrackingSpecificationResponse? ConnectionTrackingConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceNetworkInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Association.ValueEquals(other.Association)
            && Attachment.ValueEquals(other.Attachment)
            && Description.ValueEquals(other.Description)
            && Groups.ValueEquals(other.Groups)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && MacAddress.ValueEquals(other.MacAddress)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && OwnerId.ValueEquals(other.OwnerId)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && Status.ValueEquals(other.Status)
            && SubnetId.ValueEquals(other.SubnetId)
            && VpcId.ValueEquals(other.VpcId)
            && InterfaceType.ValueEquals(other.InterfaceType)
            && Ipv4Prefixes.ValueEquals(other.Ipv4Prefixes)
            && Ipv6Prefixes.ValueEquals(other.Ipv6Prefixes)
            && ConnectionTrackingConfiguration.ValueEquals(other.ConnectionTrackingConfiguration)
            && Operator.ValueEquals(other.Operator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Association);
        hash.AddValue(Attachment);
        hash.AddValue(Description);
        hash.AddValue(Groups);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(MacAddress);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(OwnerId);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(Status);
        hash.AddValue(SubnetId);
        hash.AddValue(VpcId);
        hash.AddValue(InterfaceType);
        hash.AddValue(Ipv4Prefixes);
        hash.AddValue(Ipv6Prefixes);
        hash.AddValue(ConnectionTrackingConfiguration);
        hash.AddValue(Operator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

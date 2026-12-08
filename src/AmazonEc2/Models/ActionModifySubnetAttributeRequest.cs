using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifySubnetAttributeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifySubnetAttribute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignIpv6AddressOnCreation")]
    public AttributeBooleanValue? AssignIpv6AddressOnCreation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MapPublicIpOnLaunch")]
    public AttributeBooleanValue? MapPublicIpOnLaunch { get; init; }

    /// <summary>
    /// The ID of the subnet.
    /// </summary>
    [JsonPropertyName("SubnetId")]
    public required string SubnetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MapCustomerOwnedIpOnLaunch")]
    public AttributeBooleanValue? MapCustomerOwnedIpOnLaunch { get; init; }

    /// <summary>
    /// The customer-owned IPv4 address pool associated with the subnet. You must set this value when you specify true for MapCustomerOwnedIpOnLaunch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIpv4Pool")]
    public string? CustomerOwnedIpv4Pool { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableDns64")]
    public AttributeBooleanValue? EnableDns64 { get; init; }

    /// <summary>
    /// The type of hostname to assign to instances in the subnet at launch. For IPv4-only and dual-stack (IPv4 and IPv6) subnets, an instance DNS name can be based on the instance IPv4 address (ip-name) or the instance ID (resource-name). For IPv6 only subnets, an instance DNS name must be based on the instance ID (resource-name).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsHostnameTypeOnLaunch")]
    public PrivateDnsHostnameTypeOnLaunch? PrivateDnsHostnameTypeOnLaunch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableResourceNameDnsARecordOnLaunch")]
    public AttributeBooleanValue? EnableResourceNameDnsARecordOnLaunch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableResourceNameDnsAAAARecordOnLaunch")]
    public AttributeBooleanValue? EnableResourceNameDnsAaaaRecordOnLaunch { get; init; }

    /// <summary>
    /// Indicates the device position for local network interfaces in this subnet. For example, 1 indicates local network interfaces in this subnet are the secondary network interface (eth1). A local network interface cannot be the primary network interface (eth0).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableLniAtDeviceIndex")]
    public int? EnableLniAtDeviceIndex { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableLniAtDeviceIndex")]
    public AttributeBooleanValue? DisableLniAtDeviceIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

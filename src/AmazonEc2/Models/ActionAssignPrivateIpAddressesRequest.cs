using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAssignPrivateIpAddressesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AssignPrivateIpAddresses";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// One or more IPv4 prefixes assigned to the network interface. You can't use this option if you use the Ipv4PrefixCount option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<string>? Ipv4Prefixes { get; init; }

    /// <summary>
    /// The number of IPv4 prefixes that Amazon Web Services automatically assigns to the network interface. You can't use this option if you use the Ipv4 Prefixes option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4PrefixCount")]
    public int? Ipv4PrefixCount { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceId")]
    public required string NetworkInterfaceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP addresses to be assigned as a secondary private IP address to the network interface. You can't specify this parameter when also specifying a number of secondary IP addresses. If you don't specify an IP address, Amazon EC2 automatically selects an IP address within the subnet range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<string>? PrivateIpAddresses { get; init; }

    /// <summary>
    /// The number of secondary IP addresses to assign to the network interface. You can't specify this parameter when also specifying private IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryPrivateIpAddressCount")]
    public int? SecondaryPrivateIpAddressCount { get; init; }

    /// <summary>
    /// Indicates whether to allow an IP address that is already assigned to another network interface or instance to be reassigned to the specified network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowReassignment")]
    public bool? AllowReassignment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionAssignPrivateIpAddressesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && Ipv4Prefixes.ValueEquals(other.Ipv4Prefixes)
            && Ipv4PrefixCount.ValueEquals(other.Ipv4PrefixCount)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && SecondaryPrivateIpAddressCount.ValueEquals(other.SecondaryPrivateIpAddressCount)
            && AllowReassignment.ValueEquals(other.AllowReassignment)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(Ipv4Prefixes);
        hash.AddValue(Ipv4PrefixCount);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(SecondaryPrivateIpAddressCount);
        hash.AddValue(AllowReassignment);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

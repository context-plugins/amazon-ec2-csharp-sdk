using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record UnassignIpv6AddressesResult
{
    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The IPv6 addresses that have been unassigned from the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnassignedIpv6Addresses")]
    public IReadOnlyList<string>? UnassignedIpv6Addresses { get; init; }

    /// <summary>
    /// The IPv6 prefixes that have been unassigned from the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnassignedIpv6Prefixes")]
    public IReadOnlyList<string>? UnassignedIpv6Prefixes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UnassignIpv6AddressesResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && UnassignedIpv6Addresses.ValueEquals(other.UnassignedIpv6Addresses)
            && UnassignedIpv6Prefixes.ValueEquals(other.UnassignedIpv6Prefixes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(UnassignedIpv6Addresses);
        hash.AddValue(UnassignedIpv6Prefixes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

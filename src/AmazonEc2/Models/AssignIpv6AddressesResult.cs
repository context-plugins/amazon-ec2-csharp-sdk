using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AssignIpv6AddressesResult
{
    /// <summary>
    /// The new IPv6 addresses assigned to the network interface. Existing IPv6 addresses that were assigned to the network interface before the request are not included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignedIpv6Addresses")]
    public IReadOnlyList<string>? AssignedIpv6Addresses { get; init; }

    /// <summary>
    /// The IPv6 prefixes that are assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignedIpv6Prefixes")]
    public IReadOnlyList<string>? AssignedIpv6Prefixes { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssignIpv6AddressesResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssignedIpv6Addresses.ValueEquals(other.AssignedIpv6Addresses)
            && AssignedIpv6Prefixes.ValueEquals(other.AssignedIpv6Prefixes)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssignedIpv6Addresses);
        hash.AddValue(AssignedIpv6Prefixes);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

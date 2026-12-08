using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record UnassignIpv6AddressesRequest
{
    /// <summary>
    /// The IPv6 prefixes to unassign from the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Prefixes")]
    public IReadOnlyList<string>? Ipv6Prefixes { get; init; }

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
    /// The IPv6 addresses to unassign from the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Addresses")]
    public IReadOnlyList<string>? Ipv6Addresses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UnassignIpv6AddressesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ipv6Prefixes.ValueEquals(other.Ipv6Prefixes)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ipv6Prefixes);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

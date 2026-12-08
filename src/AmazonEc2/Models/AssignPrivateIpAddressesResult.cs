using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AssignPrivateIpAddressesResult
{
    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The private IP addresses assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignedPrivateIpAddresses")]
    public IReadOnlyList<AssignedPrivateIpAddress>? AssignedPrivateIpAddresses { get; init; }

    /// <summary>
    /// The IPv4 prefixes that are assigned to the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssignedIpv4Prefixes")]
    public IReadOnlyList<Ipv4PrefixSpecification>? AssignedIpv4Prefixes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssignPrivateIpAddressesResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && AssignedPrivateIpAddresses.ValueEquals(other.AssignedPrivateIpAddresses)
            && AssignedIpv4Prefixes.ValueEquals(other.AssignedIpv4Prefixes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(AssignedPrivateIpAddresses);
        hash.AddValue(AssignedIpv4Prefixes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionUnassignPrivateIpAddressesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "UnassignPrivateIpAddresses";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IPv4 prefixes to unassign from the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<string>? Ipv4Prefixes { get; init; }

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
    /// The secondary private IP addresses to unassign from the network interface. You can specify this option multiple times to unassign more than one IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<string>? PrivateIpAddresses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionUnassignPrivateIpAddressesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && Ipv4Prefixes.ValueEquals(other.Ipv4Prefixes)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(Ipv4Prefixes);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

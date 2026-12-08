using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetIpamDiscoveredPublicAddressesResult
{
    /// <summary>
    /// IPAM discovered public addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamDiscoveredPublicAddresses")]
    public IReadOnlyList<IpamDiscoveredPublicAddress>? IpamDiscoveredPublicAddresses { get; init; }

    /// <summary>
    /// The oldest successful resource discovery time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OldestSampleTime")]
    public DateTimeOffset? OldestSampleTime { get; init; }

    /// <summary>
    /// The token to use to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetIpamDiscoveredPublicAddressesResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpamDiscoveredPublicAddresses.ValueEquals(other.IpamDiscoveredPublicAddresses)
            && OldestSampleTime.ValueEquals(other.OldestSampleTime)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpamDiscoveredPublicAddresses);
        hash.AddValue(OldestSampleTime);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

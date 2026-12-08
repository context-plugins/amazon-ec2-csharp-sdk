using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record PublicIpv4Pool
{
    /// <summary>
    /// The ID of the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolId")]
    public string? PoolId { get; init; }

    /// <summary>
    /// A description of the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The address ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolAddressRanges")]
    public IReadOnlyList<PublicIpv4PoolRange>? PoolAddressRanges { get; init; }

    /// <summary>
    /// The total number of addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAddressCount")]
    public int? TotalAddressCount { get; init; }

    /// <summary>
    /// The total number of available addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAvailableAddressCount")]
    public int? TotalAvailableAddressCount { get; init; }

    /// <summary>
    /// The name of the location from which the address pool is advertised. A network border group is a unique set of Availability Zones or Local Zones from where Amazon Web Services advertises public IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    /// <summary>
    /// Any tags for the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PublicIpv4Pool? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PoolId.ValueEquals(other.PoolId)
            && Description.ValueEquals(other.Description)
            && PoolAddressRanges.ValueEquals(other.PoolAddressRanges)
            && TotalAddressCount.ValueEquals(other.TotalAddressCount)
            && TotalAvailableAddressCount.ValueEquals(other.TotalAvailableAddressCount)
            && NetworkBorderGroup.ValueEquals(other.NetworkBorderGroup)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PoolId);
        hash.AddValue(Description);
        hash.AddValue(PoolAddressRanges);
        hash.AddValue(TotalAddressCount);
        hash.AddValue(TotalAvailableAddressCount);
        hash.AddValue(NetworkBorderGroup);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetIpamInternetRegistryAssociationAsnsResult
{
    /// <summary>
    /// The token to use to retrieve the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The ASNs registered with the internet registry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamInternetRegistryAssociationAsns")]
    public IReadOnlyList<IpamInternetRegistryAssociationAsn>? IpamInternetRegistryAssociationAsns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetIpamInternetRegistryAssociationAsnsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && IpamInternetRegistryAssociationAsns.ValueEquals(other.IpamInternetRegistryAssociationAsns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(IpamInternetRegistryAssociationAsns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

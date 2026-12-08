using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeprovisionPublicIpv4PoolCidrResult
{
    /// <summary>
    /// The ID of the pool that you deprovisioned the CIDR from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolId")]
    public string? PoolId { get; init; }

    /// <summary>
    /// The deprovisioned CIDRs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeprovisionedAddresses")]
    public IReadOnlyList<string>? DeprovisionedAddresses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeprovisionPublicIpv4PoolCidrResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PoolId.ValueEquals(other.PoolId)
            && DeprovisionedAddresses.ValueEquals(other.DeprovisionedAddresses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PoolId);
        hash.AddValue(DeprovisionedAddresses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

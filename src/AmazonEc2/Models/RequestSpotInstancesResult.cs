using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RequestSpotInstancesResult
{
    /// <summary>
    /// The Spot Instance requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotInstanceRequests")]
    public IReadOnlyList<SpotInstanceRequest>? SpotInstanceRequests { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestSpotInstancesResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SpotInstanceRequests.ValueEquals(other.SpotInstanceRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SpotInstanceRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

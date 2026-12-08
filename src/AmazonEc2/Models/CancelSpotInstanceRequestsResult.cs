using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CancelSpotInstanceRequestsResult
{
    /// <summary>
    /// The Spot Instance requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancelledSpotInstanceRequests")]
    public IReadOnlyList<CancelledSpotInstanceRequest>? CancelledSpotInstanceRequests { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CancelSpotInstanceRequestsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CancelledSpotInstanceRequests.ValueEquals(other.CancelledSpotInstanceRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CancelledSpotInstanceRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

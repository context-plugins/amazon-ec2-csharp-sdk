using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record PurchaseCapacityBlockResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservation")]
    public CapacityReservationAmazonElasticComputeCloudOperationsApi? CapacityReservation { get; init; }

    /// <summary>
    /// The Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlocks")]
    public IReadOnlyList<CapacityBlock>? CapacityBlocks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurchaseCapacityBlockResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservation.ValueEquals(other.CapacityReservation)
            && CapacityBlocks.ValueEquals(other.CapacityBlocks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservation);
        hash.AddValue(CapacityBlocks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

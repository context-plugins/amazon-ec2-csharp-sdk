using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record PurchaseCapacityBlockExtensionResult
{
    /// <summary>
    /// The purchased Capacity Block extensions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensions")]
    public IReadOnlyList<CapacityBlockExtension>? CapacityBlockExtensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurchaseCapacityBlockExtensionResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityBlockExtensions.ValueEquals(other.CapacityBlockExtensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityBlockExtensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

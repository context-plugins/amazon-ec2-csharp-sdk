using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateReservedInstancesListingResult
{
    /// <summary>
    /// Information about the Standard Reserved Instance listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesListings")]
    public IReadOnlyList<ReservedInstancesListing>? ReservedInstancesListings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateReservedInstancesListingResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservedInstancesListings.ValueEquals(other.ReservedInstancesListings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReservedInstancesListings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

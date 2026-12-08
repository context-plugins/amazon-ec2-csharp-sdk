using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DescribeAggregateIdFormatResult
{
    /// <summary>
    /// Indicates whether all resource types in the Region are configured to use longer IDs. This value is only true if all users are configured to use longer IDs for all resources types in the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseLongIdsAggregated")]
    public bool? UseLongIdsAggregated { get; init; }

    /// <summary>
    /// Information about each resource's ID format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statuses")]
    public IReadOnlyList<IdFormat>? Statuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAggregateIdFormatResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UseLongIdsAggregated.ValueEquals(other.UseLongIdsAggregated)
            && Statuses.ValueEquals(other.Statuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UseLongIdsAggregated);
        hash.AddValue(Statuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

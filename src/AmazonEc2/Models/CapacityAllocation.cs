using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityAllocation
{
    /// <summary>
    /// The usage type. used indicates that the instance capacity is in use by instances that are running in the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationType")]
    public AllocationType? AllocationType { get; init; }

    /// <summary>
    /// The amount of instance capacity associated with the usage. For example a value of 4 indicates that instance capacity for 4 instances is currently in use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// Additional metadata associated with the capacity allocation. Each entry contains a key-value pair providing context about the allocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationMetadata")]
    public IReadOnlyList<CapacityAllocationMetadataEntry>? AllocationMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityAllocation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllocationType.ValueEquals(other.AllocationType)
            && Count.ValueEquals(other.Count)
            && AllocationMetadata.ValueEquals(other.AllocationMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllocationType);
        hash.AddValue(Count);
        hash.AddValue(AllocationMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

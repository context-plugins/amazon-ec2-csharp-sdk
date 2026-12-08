using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record MetricDataResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dimension")]
    public CapacityManagerDimension? Dimension { get; init; }

    /// <summary>
    /// The timestamp for this data point, indicating when the capacity usage occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The metric values and statistics for this data point, containing the actual capacity usage numbers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricValues")]
    public IReadOnlyList<MetricValue>? MetricValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricDataResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Dimension.ValueEquals(other.Dimension)
            && Timestamp.ValueEquals(other.Timestamp)
            && MetricValues.ValueEquals(other.MetricValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Dimension);
        hash.AddValue(Timestamp);
        hash.AddValue(MetricValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

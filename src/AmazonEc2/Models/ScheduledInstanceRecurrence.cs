using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ScheduledInstanceRecurrence
{
    /// <summary>
    /// The frequency (Daily, Weekly, or Monthly).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Frequency")]
    public string? Frequency { get; init; }

    /// <summary>
    /// The interval quantity. The interval unit depends on the value of frequency. For example, every 2 weeks or every 2 months.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interval")]
    public int? Interval { get; init; }

    /// <summary>
    /// The days. For a monthly schedule, this is one or more days of the month (1-31). For a weekly schedule, this is one or more days of the week (1-7, where 1 is Sunday).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OccurrenceDaySet")]
    public IReadOnlyList<int>? OccurrenceDaySet { get; init; }

    /// <summary>
    /// Indicates whether the occurrence is relative to the end of the specified week or month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OccurrenceRelativeToEnd")]
    public bool? OccurrenceRelativeToEnd { get; init; }

    /// <summary>
    /// The unit for occurrenceDaySet (DayOfWeek or DayOfMonth).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OccurrenceUnit")]
    public string? OccurrenceUnit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScheduledInstanceRecurrence? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Frequency.ValueEquals(other.Frequency)
            && Interval.ValueEquals(other.Interval)
            && OccurrenceDaySet.ValueEquals(other.OccurrenceDaySet)
            && OccurrenceRelativeToEnd.ValueEquals(other.OccurrenceRelativeToEnd)
            && OccurrenceUnit.ValueEquals(other.OccurrenceUnit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Frequency);
        hash.AddValue(Interval);
        hash.AddValue(OccurrenceDaySet);
        hash.AddValue(OccurrenceRelativeToEnd);
        hash.AddValue(OccurrenceUnit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

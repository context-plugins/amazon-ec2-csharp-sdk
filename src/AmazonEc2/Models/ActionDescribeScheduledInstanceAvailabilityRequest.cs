using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDescribeScheduledInstanceAvailabilityRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeScheduledInstanceAvailability";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The filters. availability-zone - The Availability Zone (for example, us-west-2a). instance-type - The instance type (for example, c4.large). platform - The platform (Linux/UNIX or Windows).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    [JsonPropertyName("FirstSlotStartTimeRange")]
    public required SlotDateTimeRangeRequest FirstSlotStartTimeRange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of results to return in a single call. This value can be between 5 and 300. The default value is 300. To retrieve the remaining results, make another call with the returned NextToken value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The maximum available duration, in hours. This value must be greater than MinSlotDurationInHours and less than 1,720.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSlotDurationInHours")]
    public int? MaxSlotDurationInHours { get; init; }

    /// <summary>
    /// The minimum available duration, in hours. The minimum required duration is 1,200 hours per year. For example, the minimum daily schedule is 4 hours, the minimum weekly schedule is 24 hours, and the minimum monthly schedule is 100 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinSlotDurationInHours")]
    public int? MinSlotDurationInHours { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonPropertyName("Recurrence")]
    public required ScheduledInstanceRecurrenceRequest Recurrence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeScheduledInstanceAvailabilityRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && Filters.ValueEquals(other.Filters)
            && FirstSlotStartTimeRange.ValueEquals(other.FirstSlotStartTimeRange)
            && MaxResults.ValueEquals(other.MaxResults)
            && MaxSlotDurationInHours.ValueEquals(other.MaxSlotDurationInHours)
            && MinSlotDurationInHours.ValueEquals(other.MinSlotDurationInHours)
            && NextToken.ValueEquals(other.NextToken)
            && Recurrence.ValueEquals(other.Recurrence)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(Filters);
        hash.AddValue(FirstSlotStartTimeRange);
        hash.AddValue(MaxResults);
        hash.AddValue(MaxSlotDurationInHours);
        hash.AddValue(MinSlotDurationInHours);
        hash.AddValue(NextToken);
        hash.AddValue(Recurrence);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

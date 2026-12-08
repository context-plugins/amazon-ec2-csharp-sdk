using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DescribeSpotFleetRequestHistoryResponse
{
    /// <summary>
    /// Information about the events in the history of the Spot Fleet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HistoryRecords")]
    public IReadOnlyList<HistoryRecord>? HistoryRecords { get; init; }

    /// <summary>
    /// The last date and time for the events, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ). All records up to this time were retrieved. If nextToken indicates that there are more items, this value is not present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastEvaluatedTime")]
    public DateTimeOffset? LastEvaluatedTime { get; init; }

    /// <summary>
    /// The token to include in another request to get the next page of items. This value is null when there are no more items to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The ID of the Spot Fleet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotFleetRequestId")]
    public string? SpotFleetRequestId { get; init; }

    /// <summary>
    /// The starting date and time for the events, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeSpotFleetRequestHistoryResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HistoryRecords.ValueEquals(other.HistoryRecords)
            && LastEvaluatedTime.ValueEquals(other.LastEvaluatedTime)
            && NextToken.ValueEquals(other.NextToken)
            && SpotFleetRequestId.ValueEquals(other.SpotFleetRequestId)
            && StartTime.ValueEquals(other.StartTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HistoryRecords);
        hash.AddValue(LastEvaluatedTime);
        hash.AddValue(NextToken);
        hash.AddValue(SpotFleetRequestId);
        hash.AddValue(StartTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDescribeNetworkInsightsAnalysesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeNetworkInsightsAnalyses";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the network insights analyses. You must specify either analysis IDs or a path ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAnalysisIds")]
    public IReadOnlyList<string>? NetworkInsightsAnalysisIds { get; init; }

    /// <summary>
    /// The ID of the path. You must specify either a path ID or analysis IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsPathId")]
    public string? NetworkInsightsPathId { get; init; }

    /// <summary>
    /// The time when the network insights analyses started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisStartTime")]
    public DateTimeOffset? AnalysisStartTime { get; init; }

    /// <summary>
    /// The time when the network insights analyses ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisEndTime")]
    public DateTimeOffset? AnalysisEndTime { get; init; }

    /// <summary>
    /// The filters. The following are the possible values: path-found - A Boolean value that indicates whether a feasible path is found. status - The status of the analysis (running | succeeded | failed).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    /// <summary>
    /// The maximum number of results to return with a single call. To retrieve the remaining results, make another call with the returned nextToken value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeNetworkInsightsAnalysesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && NetworkInsightsAnalysisIds.ValueEquals(other.NetworkInsightsAnalysisIds)
            && NetworkInsightsPathId.ValueEquals(other.NetworkInsightsPathId)
            && AnalysisStartTime.ValueEquals(other.AnalysisStartTime)
            && AnalysisEndTime.ValueEquals(other.AnalysisEndTime)
            && Filters.ValueEquals(other.Filters)
            && MaxResults.ValueEquals(other.MaxResults)
            && DryRun.ValueEquals(other.DryRun)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(NetworkInsightsAnalysisIds);
        hash.AddValue(NetworkInsightsPathId);
        hash.AddValue(AnalysisStartTime);
        hash.AddValue(AnalysisEndTime);
        hash.AddValue(Filters);
        hash.AddValue(MaxResults);
        hash.AddValue(DryRun);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

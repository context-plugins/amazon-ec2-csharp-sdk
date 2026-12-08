using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDescribeNetworkInsightsAccessScopeAnalysesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeNetworkInsightsAccessScopeAnalyses";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IDs of the Network Access Scope analyses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeAnalysisIds")]
    public IReadOnlyList<string>? NetworkInsightsAccessScopeAnalysisIds { get; init; }

    /// <summary>
    /// The ID of the Network Access Scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeId")]
    public string? NetworkInsightsAccessScopeId { get; init; }

    /// <summary>
    /// Filters the results based on the start time. The analysis must have started on or after this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisStartTimeBegin")]
    public DateTimeOffset? AnalysisStartTimeBegin { get; init; }

    /// <summary>
    /// Filters the results based on the start time. The analysis must have started on or before this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisStartTimeEnd")]
    public DateTimeOffset? AnalysisStartTimeEnd { get; init; }

    /// <summary>
    /// There are no supported filters.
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

    public virtual bool Equals(ActionDescribeNetworkInsightsAccessScopeAnalysesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && NetworkInsightsAccessScopeAnalysisIds.ValueEquals(other.NetworkInsightsAccessScopeAnalysisIds)
            && NetworkInsightsAccessScopeId.ValueEquals(other.NetworkInsightsAccessScopeId)
            && AnalysisStartTimeBegin.ValueEquals(other.AnalysisStartTimeBegin)
            && AnalysisStartTimeEnd.ValueEquals(other.AnalysisStartTimeEnd)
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
        hash.AddValue(NetworkInsightsAccessScopeAnalysisIds);
        hash.AddValue(NetworkInsightsAccessScopeId);
        hash.AddValue(AnalysisStartTimeBegin);
        hash.AddValue(AnalysisStartTimeEnd);
        hash.AddValue(Filters);
        hash.AddValue(MaxResults);
        hash.AddValue(DryRun);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

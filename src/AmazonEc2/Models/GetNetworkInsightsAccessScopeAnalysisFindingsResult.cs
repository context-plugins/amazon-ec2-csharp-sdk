using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetNetworkInsightsAccessScopeAnalysisFindingsResult
{
    /// <summary>
    /// The ID of the Network Access Scope analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeAnalysisId")]
    public string? NetworkInsightsAccessScopeAnalysisId { get; init; }

    /// <summary>
    /// The status of Network Access Scope Analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisStatus")]
    public AnalysisStatus? AnalysisStatus { get; init; }

    /// <summary>
    /// The findings associated with Network Access Scope Analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisFindings")]
    public IReadOnlyList<AccessScopeAnalysisFinding>? AnalysisFindings { get; init; }

    /// <summary>
    /// The token to use to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetNetworkInsightsAccessScopeAnalysisFindingsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInsightsAccessScopeAnalysisId.ValueEquals(other.NetworkInsightsAccessScopeAnalysisId)
            && AnalysisStatus.ValueEquals(other.AnalysisStatus)
            && AnalysisFindings.ValueEquals(other.AnalysisFindings)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInsightsAccessScopeAnalysisId);
        hash.AddValue(AnalysisStatus);
        hash.AddValue(AnalysisFindings);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

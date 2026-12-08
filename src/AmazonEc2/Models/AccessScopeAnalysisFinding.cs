using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AccessScopeAnalysisFinding
{
    /// <summary>
    /// The ID of the Network Access Scope analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeAnalysisId")]
    public string? NetworkInsightsAccessScopeAnalysisId { get; init; }

    /// <summary>
    /// The ID of the Network Access Scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeId")]
    public string? NetworkInsightsAccessScopeId { get; init; }

    /// <summary>
    /// The ID of the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingId")]
    public string? FindingId { get; init; }

    /// <summary>
    /// The finding components.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingComponents")]
    public IReadOnlyList<PathComponent>? FindingComponents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccessScopeAnalysisFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInsightsAccessScopeAnalysisId.ValueEquals(other.NetworkInsightsAccessScopeAnalysisId)
            && NetworkInsightsAccessScopeId.ValueEquals(other.NetworkInsightsAccessScopeId)
            && FindingId.ValueEquals(other.FindingId)
            && FindingComponents.ValueEquals(other.FindingComponents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInsightsAccessScopeAnalysisId);
        hash.AddValue(NetworkInsightsAccessScopeId);
        hash.AddValue(FindingId);
        hash.AddValue(FindingComponents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

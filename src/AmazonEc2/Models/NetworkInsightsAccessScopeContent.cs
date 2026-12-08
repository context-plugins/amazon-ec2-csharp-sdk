using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record NetworkInsightsAccessScopeContent
{
    /// <summary>
    /// The ID of the Network Access Scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeId")]
    public string? NetworkInsightsAccessScopeId { get; init; }

    /// <summary>
    /// The paths to match.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchPaths")]
    public IReadOnlyList<AccessScopePath>? MatchPaths { get; init; }

    /// <summary>
    /// The paths to exclude.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludePaths")]
    public IReadOnlyList<AccessScopePath>? ExcludePaths { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInsightsAccessScopeContent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInsightsAccessScopeId.ValueEquals(other.NetworkInsightsAccessScopeId)
            && MatchPaths.ValueEquals(other.MatchPaths)
            && ExcludePaths.ValueEquals(other.ExcludePaths)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInsightsAccessScopeId);
        hash.AddValue(MatchPaths);
        hash.AddValue(ExcludePaths);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

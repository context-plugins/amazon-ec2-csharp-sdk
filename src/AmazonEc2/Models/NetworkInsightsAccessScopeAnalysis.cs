using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NetworkInsightsAccessScopeAnalysis
{
    /// <summary>
    /// The ID of the Network Access Scope analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeAnalysisId")]
    public string? NetworkInsightsAccessScopeAnalysisId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Network Access Scope analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeAnalysisArn")]
    public string? NetworkInsightsAccessScopeAnalysisArn { get; init; }

    /// <summary>
    /// The ID of the Network Access Scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeId")]
    public string? NetworkInsightsAccessScopeId { get; init; }

    /// <summary>
    /// The status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusNetworkInsightsAccessScopeAnalysis? Status { get; init; }

    /// <summary>
    /// The status message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The warning message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarningMessage")]
    public string? WarningMessage { get; init; }

    /// <summary>
    /// The analysis start date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The analysis end date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Indicates whether there are findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingsFound")]
    public FindingsFound? FindingsFound { get; init; }

    /// <summary>
    /// The number of network interfaces analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalyzedEniCount")]
    public int? AnalyzedEniCount { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInsightsAccessScopeAnalysis? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInsightsAccessScopeAnalysisId.ValueEquals(other.NetworkInsightsAccessScopeAnalysisId)
            && NetworkInsightsAccessScopeAnalysisArn.ValueEquals(other.NetworkInsightsAccessScopeAnalysisArn)
            && NetworkInsightsAccessScopeId.ValueEquals(other.NetworkInsightsAccessScopeId)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && WarningMessage.ValueEquals(other.WarningMessage)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && FindingsFound.ValueEquals(other.FindingsFound)
            && AnalyzedEniCount.ValueEquals(other.AnalyzedEniCount)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInsightsAccessScopeAnalysisId);
        hash.AddValue(NetworkInsightsAccessScopeAnalysisArn);
        hash.AddValue(NetworkInsightsAccessScopeId);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(WarningMessage);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(FindingsFound);
        hash.AddValue(AnalyzedEniCount);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

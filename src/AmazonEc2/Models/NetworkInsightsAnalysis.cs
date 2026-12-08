using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NetworkInsightsAnalysis
{
    /// <summary>
    /// The ID of the network insights analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAnalysisId")]
    public string? NetworkInsightsAnalysisId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the network insights analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAnalysisArn")]
    public string? NetworkInsightsAnalysisArn { get; init; }

    /// <summary>
    /// The ID of the path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsPathId")]
    public string? NetworkInsightsPathId { get; init; }

    /// <summary>
    /// The member accounts that contain resources that the path can traverse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAccounts")]
    public IReadOnlyList<string>? AdditionalAccounts { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARN) of the resources that the path must traverse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterInArns")]
    public IReadOnlyList<string>? FilterInArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARN) of the resources that the path must ignore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterOutArns")]
    public IReadOnlyList<string>? FilterOutArns { get; init; }

    /// <summary>
    /// The time the analysis started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The status of the network insights analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusNetworkInsightsAnalysis? Status { get; init; }

    /// <summary>
    /// The status message, if the status is failed.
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
    /// Indicates whether the destination is reachable from the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPathFound")]
    public bool? NetworkPathFound { get; init; }

    /// <summary>
    /// The components in the path from source to destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForwardPathComponents")]
    public IReadOnlyList<PathComponent>? ForwardPathComponents { get; init; }

    /// <summary>
    /// The components in the path from destination to source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnPathComponents")]
    public IReadOnlyList<PathComponent>? ReturnPathComponents { get; init; }

    /// <summary>
    /// The explanations. For more information, see Reachability Analyzer explanation codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Explanations")]
    public IReadOnlyList<Explanation>? Explanations { get; init; }

    /// <summary>
    /// Potential intermediate components.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlternatePathHints")]
    public IReadOnlyList<AlternatePathHint>? AlternatePathHints { get; init; }

    /// <summary>
    /// Potential intermediate accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuggestedAccounts")]
    public IReadOnlyList<string>? SuggestedAccounts { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInsightsAnalysis? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInsightsAnalysisId.ValueEquals(other.NetworkInsightsAnalysisId)
            && NetworkInsightsAnalysisArn.ValueEquals(other.NetworkInsightsAnalysisArn)
            && NetworkInsightsPathId.ValueEquals(other.NetworkInsightsPathId)
            && AdditionalAccounts.ValueEquals(other.AdditionalAccounts)
            && FilterInArns.ValueEquals(other.FilterInArns)
            && FilterOutArns.ValueEquals(other.FilterOutArns)
            && StartDate.ValueEquals(other.StartDate)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && WarningMessage.ValueEquals(other.WarningMessage)
            && NetworkPathFound.ValueEquals(other.NetworkPathFound)
            && ForwardPathComponents.ValueEquals(other.ForwardPathComponents)
            && ReturnPathComponents.ValueEquals(other.ReturnPathComponents)
            && Explanations.ValueEquals(other.Explanations)
            && AlternatePathHints.ValueEquals(other.AlternatePathHints)
            && SuggestedAccounts.ValueEquals(other.SuggestedAccounts)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInsightsAnalysisId);
        hash.AddValue(NetworkInsightsAnalysisArn);
        hash.AddValue(NetworkInsightsPathId);
        hash.AddValue(AdditionalAccounts);
        hash.AddValue(FilterInArns);
        hash.AddValue(FilterOutArns);
        hash.AddValue(StartDate);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(WarningMessage);
        hash.AddValue(NetworkPathFound);
        hash.AddValue(ForwardPathComponents);
        hash.AddValue(ReturnPathComponents);
        hash.AddValue(Explanations);
        hash.AddValue(AlternatePathHints);
        hash.AddValue(SuggestedAccounts);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

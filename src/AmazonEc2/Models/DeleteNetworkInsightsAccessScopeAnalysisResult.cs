using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeleteNetworkInsightsAccessScopeAnalysisResult
{
    /// <summary>
    /// The ID of the Network Access Scope analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeAnalysisId")]
    public string? NetworkInsightsAccessScopeAnalysisId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

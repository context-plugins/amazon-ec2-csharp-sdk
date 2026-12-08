using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateNetworkInsightsAccessScopeResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScope")]
    public NetworkInsightsAccessScope? NetworkInsightsAccessScope { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeContent")]
    public NetworkInsightsAccessScopeContent? NetworkInsightsAccessScopeContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

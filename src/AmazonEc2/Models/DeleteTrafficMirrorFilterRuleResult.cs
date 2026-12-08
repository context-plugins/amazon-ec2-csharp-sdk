using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeleteTrafficMirrorFilterRuleResult
{
    /// <summary>
    /// The ID of the deleted Traffic Mirror rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorFilterRuleId")]
    public string? TrafficMirrorFilterRuleId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

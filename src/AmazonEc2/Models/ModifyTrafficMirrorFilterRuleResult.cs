using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyTrafficMirrorFilterRuleResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorFilterRule")]
    public TrafficMirrorFilterRuleAmazonElasticComputeCloudTrafficMirrorFilterRuleApi? TrafficMirrorFilterRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

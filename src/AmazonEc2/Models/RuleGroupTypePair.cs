using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RuleGroupTypePair
{
    /// <summary>
    /// The ARN of the rule group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleGroupArn")]
    public string? RuleGroupArn { get; init; }

    /// <summary>
    /// The rule group type. The possible values are Domain List and Suricata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleGroupType")]
    public string? RuleGroupType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

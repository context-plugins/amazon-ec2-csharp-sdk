using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record UpdateSecurityGroupRuleDescriptionsIngressResult
{
    /// <summary>
    /// Returns true if the request succeeds; otherwise, returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Return")]
    public bool? Return { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

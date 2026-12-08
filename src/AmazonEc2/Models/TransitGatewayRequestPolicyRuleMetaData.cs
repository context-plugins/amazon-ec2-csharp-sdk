using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TransitGatewayRequestPolicyRuleMetaData
{
    /// <summary>
    /// The key of the metadata pair for the policy rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetaDataKey")]
    public string? MetaDataKey { get; init; }

    /// <summary>
    /// The value of the metadata pair for the policy rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetaDataValue")]
    public string? MetaDataValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

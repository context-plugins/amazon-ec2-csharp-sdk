using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TransitGatewayPolicyRuleMetaData
{
    /// <summary>
    /// The key name for the transit gateway policy rule meta data tag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetaDataKey")]
    public string? MetaDataKey { get; init; }

    /// <summary>
    /// The value of the key for the transit gateway policy rule meta data tag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetaDataValue")]
    public string? MetaDataValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

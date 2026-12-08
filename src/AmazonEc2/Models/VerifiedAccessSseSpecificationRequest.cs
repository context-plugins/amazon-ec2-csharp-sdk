using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessSseSpecificationRequest
{
    /// <summary>
    /// Enable or disable the use of customer managed KMS keys for server side encryption. Valid values: True | False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerManagedKeyEnabled")]
    public bool? CustomerManagedKeyEnabled { get; init; }

    /// <summary>
    /// The ARN of the KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

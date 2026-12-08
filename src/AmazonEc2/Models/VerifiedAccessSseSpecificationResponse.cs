using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessSseSpecificationResponse
{
    /// <summary>
    /// Indicates whether customer managed KMS keys are in use for server side encryption. Valid values: True | False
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

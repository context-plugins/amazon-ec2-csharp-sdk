using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record AccountVpcEncryptionControl
{
    /// <summary>
    /// The current state of the account-level VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudOperationsApi? State { get; init; }

    /// <summary>
    /// The encryption mode for the account-level VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public ModeAmazonElasticComputeCloudOperationsApi? Mode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclusions")]
    public AccountVpcEncryptionControlExclusions? Exclusions { get; init; }

    /// <summary>
    /// The entity that manages the account-level VPC Encryption Control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedBy")]
    public ManagedByAmazonElasticComputeCloudOperationsApi? ManagedBy { get; init; }

    /// <summary>
    /// The date and time when the account-level VPC Encryption Control configuration was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTimestamp")]
    public DateTimeOffset? LastUpdateTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

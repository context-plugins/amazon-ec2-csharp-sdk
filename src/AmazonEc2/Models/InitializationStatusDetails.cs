using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InitializationStatusDetails
{
    /// <summary>
    /// The method used for volume initialization. Possible values include: default - Volume initialized using the default volume initialization rate or fast snapshot restore. provisioned-rate - Volume initialized using an Amazon EBS Provisioned Rate for Volume Initialization. volume-copy - Volume copy initialized at the rate for volume copies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitializationType")]
    public InitializationType? InitializationType { get; init; }

    /// <summary>
    /// The current volume initialization progress as a percentage (0-100). Returns 100 when volume initialization has completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Progress")]
    public int? Progress { get; init; }

    /// <summary>
    /// The estimated remaining time, in seconds, for volume initialization to complete. Returns 0 when volume initialization has completed. Only available for volumes created with Amazon EBS Provisioned Rate for Volume Initialization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedTimeToCompleteInSeconds")]
    public int? EstimatedTimeToCompleteInSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

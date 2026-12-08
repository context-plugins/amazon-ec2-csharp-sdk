using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FastLaunchSnapshotConfigurationResponse
{
    /// <summary>
    /// The number of pre-provisioned snapshots requested to keep on hand for a Windows fast launch enabled AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetResourceCount")]
    public int? TargetResourceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

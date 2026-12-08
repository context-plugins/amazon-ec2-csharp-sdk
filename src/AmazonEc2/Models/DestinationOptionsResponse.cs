using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DestinationOptionsResponse
{
    /// <summary>
    /// The format for the flow log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileFormat")]
    public FileFormatDestinationOptionsResponse? FileFormat { get; init; }

    /// <summary>
    /// Indicates whether to use Hive-compatible prefixes for flow logs stored in Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HiveCompatiblePartitions")]
    public bool? HiveCompatiblePartitions { get; init; }

    /// <summary>
    /// Indicates whether to partition the flow log per hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerHourPartition")]
    public bool? PerHourPartition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

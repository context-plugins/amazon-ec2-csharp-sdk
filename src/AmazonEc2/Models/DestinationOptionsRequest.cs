using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DestinationOptionsRequest
{
    /// <summary>
    /// The format for the flow log. The default is plain-text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileFormat")]
    public FileFormat? FileFormat { get; init; }

    /// <summary>
    /// Indicates whether to use Hive-compatible prefixes for flow logs stored in Amazon S3. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HiveCompatiblePartitions")]
    public bool? HiveCompatiblePartitions { get; init; }

    /// <summary>
    /// Indicates whether to partition the flow log per hour. This reduces the cost and response time for queries. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerHourPartition")]
    public bool? PerHourPartition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

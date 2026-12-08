using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record EbsCardInfo
{
    /// <summary>
    /// The index of the EBS card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsCardIndex")]
    public int? EbsCardIndex { get; init; }

    /// <summary>
    /// The baseline bandwidth performance for the EBS card, in Mbps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineBandwidthInMbps")]
    public int? BaselineBandwidthInMbps { get; init; }

    /// <summary>
    /// The baseline throughput performance for the EBS card, in MBps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineThroughputInMBps")]
    public double? BaselineThroughputInMBps { get; init; }

    /// <summary>
    /// The baseline IOPS performance for the EBS card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineIops")]
    public int? BaselineIops { get; init; }

    /// <summary>
    /// The maximum bandwidth performance for the EBS card, in Mbps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumBandwidthInMbps")]
    public int? MaximumBandwidthInMbps { get; init; }

    /// <summary>
    /// The maximum throughput performance for the EBS card, in MBps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumThroughputInMBps")]
    public double? MaximumThroughputInMBps { get; init; }

    /// <summary>
    /// The maximum IOPS performance for the EBS card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumIops")]
    public int? MaximumIops { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

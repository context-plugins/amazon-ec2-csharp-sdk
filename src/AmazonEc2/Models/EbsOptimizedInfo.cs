using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record EbsOptimizedInfo
{
    /// <summary>
    /// The baseline bandwidth performance for an EBS-optimized instance type, in Mbps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineBandwidthInMbps")]
    public int? BaselineBandwidthInMbps { get; init; }

    /// <summary>
    /// The baseline throughput performance for an EBS-optimized instance type, in MB/s.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineThroughputInMBps")]
    public double? BaselineThroughputInMBps { get; init; }

    /// <summary>
    /// The baseline input/output storage operations per seconds for an EBS-optimized instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineIops")]
    public int? BaselineIops { get; init; }

    /// <summary>
    /// The maximum bandwidth performance for an EBS-optimized instance type, in Mbps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumBandwidthInMbps")]
    public int? MaximumBandwidthInMbps { get; init; }

    /// <summary>
    /// The maximum throughput performance for an EBS-optimized instance type, in MB/s.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumThroughputInMBps")]
    public double? MaximumThroughputInMBps { get; init; }

    /// <summary>
    /// The maximum input/output storage operations per second for an EBS-optimized instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumIops")]
    public int? MaximumIops { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

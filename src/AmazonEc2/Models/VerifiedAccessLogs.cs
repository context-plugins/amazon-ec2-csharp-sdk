using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessLogs
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3")]
    public VerifiedAccessLogS3Destination? S3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogs")]
    public VerifiedAccessLogCloudWatchLogsDestination? CloudWatchLogs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisDataFirehose")]
    public VerifiedAccessLogKinesisDataFirehoseDestination? KinesisDataFirehose { get; init; }

    /// <summary>
    /// The log version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogVersion")]
    public string? LogVersion { get; init; }

    /// <summary>
    /// Indicates whether trust data is included in the logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeTrustContext")]
    public bool? IncludeTrustContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

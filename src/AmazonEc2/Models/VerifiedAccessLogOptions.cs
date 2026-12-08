using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessLogOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3")]
    public VerifiedAccessLogS3DestinationOptions? S3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogs")]
    public VerifiedAccessLogCloudWatchLogsDestinationOptions? CloudWatchLogs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisDataFirehose")]
    public VerifiedAccessLogKinesisDataFirehoseDestinationOptions? KinesisDataFirehose { get; init; }

    /// <summary>
    /// The logging version. Valid values: ocsf-0.1 | ocsf-1.0.0-rc.2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogVersion")]
    public string? LogVersion { get; init; }

    /// <summary>
    /// Indicates whether to include trust data sent by trust providers in the logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeTrustContext")]
    public bool? IncludeTrustContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

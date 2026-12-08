using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record StoreImageTaskResult
{
    /// <summary>
    /// The ID of the AMI that is being stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmiId")]
    public string? AmiId { get; init; }

    /// <summary>
    /// The time the task started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskStartTime")]
    public DateTimeOffset? TaskStartTime { get; init; }

    /// <summary>
    /// The name of the Amazon S3 bucket that contains the stored AMI object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bucket")]
    public string? Bucket { get; init; }

    /// <summary>
    /// The name of the stored AMI object in the bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3objectKey")]
    public string? S3ObjectKey { get; init; }

    /// <summary>
    /// The progress of the task as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgressPercentage")]
    public int? ProgressPercentage { get; init; }

    /// <summary>
    /// The state of the store task (InProgress, Completed, or Failed).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StoreTaskState")]
    public string? StoreTaskState { get; init; }

    /// <summary>
    /// If the tasks fails, the reason for the failure is returned. If the task succeeds, null is returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StoreTaskFailureReason")]
    public string? StoreTaskFailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

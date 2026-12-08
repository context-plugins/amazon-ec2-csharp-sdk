using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityManagerDataExportResponse
{
    /// <summary>
    /// The unique identifier for the data export configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerDataExportId")]
    public string? CapacityManagerDataExportId { get; init; }

    /// <summary>
    /// The name of the S3 bucket where export files are delivered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketName")]
    public string? S3BucketName { get; init; }

    /// <summary>
    /// The S3 key prefix used for organizing export files within the bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketPrefix")]
    public string? S3BucketPrefix { get; init; }

    /// <summary>
    /// The frequency at which data exports are generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schedule")]
    public Schedule? Schedule { get; init; }

    /// <summary>
    /// The file format of the exported data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputFormat")]
    public OutputFormat? OutputFormat { get; init; }

    /// <summary>
    /// The timestamp when the data export configuration was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The status of the most recent export delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryStatus")]
    public LatestDeliveryStatus? LatestDeliveryStatus { get; init; }

    /// <summary>
    /// A message describing the status of the most recent export delivery, including any error details if the delivery failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryStatusMessage")]
    public string? LatestDeliveryStatusMessage { get; init; }

    /// <summary>
    /// The S3 URI of the most recently delivered export file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryS3LocationUri")]
    public string? LatestDeliveryS3LocationUri { get; init; }

    /// <summary>
    /// The timestamp when the most recent export was delivered to S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeliveryTime")]
    public DateTimeOffset? LatestDeliveryTime { get; init; }

    /// <summary>
    /// The tags associated with the data export configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityManagerDataExportResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityManagerDataExportId.ValueEquals(other.CapacityManagerDataExportId)
            && S3BucketName.ValueEquals(other.S3BucketName)
            && S3BucketPrefix.ValueEquals(other.S3BucketPrefix)
            && Schedule.ValueEquals(other.Schedule)
            && OutputFormat.ValueEquals(other.OutputFormat)
            && CreateTime.ValueEquals(other.CreateTime)
            && LatestDeliveryStatus.ValueEquals(other.LatestDeliveryStatus)
            && LatestDeliveryStatusMessage.ValueEquals(other.LatestDeliveryStatusMessage)
            && LatestDeliveryS3LocationUri.ValueEquals(other.LatestDeliveryS3LocationUri)
            && LatestDeliveryTime.ValueEquals(other.LatestDeliveryTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityManagerDataExportId);
        hash.AddValue(S3BucketName);
        hash.AddValue(S3BucketPrefix);
        hash.AddValue(Schedule);
        hash.AddValue(OutputFormat);
        hash.AddValue(CreateTime);
        hash.AddValue(LatestDeliveryStatus);
        hash.AddValue(LatestDeliveryStatusMessage);
        hash.AddValue(LatestDeliveryS3LocationUri);
        hash.AddValue(LatestDeliveryTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

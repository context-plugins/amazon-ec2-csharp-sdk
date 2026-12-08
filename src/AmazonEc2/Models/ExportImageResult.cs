using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ExportImageResult
{
    /// <summary>
    /// A description of the image being exported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The disk image format for the exported image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiskImageFormat")]
    public DiskImageFormatExportImageResult? DiskImageFormat { get; init; }

    /// <summary>
    /// The ID of the export image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportImageTaskId")]
    public string? ExportImageTaskId { get; init; }

    /// <summary>
    /// The ID of the image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The name of the role that grants VM Import/Export permission to export images to your Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleName")]
    public string? RoleName { get; init; }

    /// <summary>
    /// The percent complete of the export image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Progress")]
    public string? Progress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ExportLocation")]
    public ExportTaskS3Location? S3ExportLocation { get; init; }

    /// <summary>
    /// The status of the export image task. The possible values are active, completed, deleting, and deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The status message for the export image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// Any tags assigned to the export image task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportImageResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && DiskImageFormat.ValueEquals(other.DiskImageFormat)
            && ExportImageTaskId.ValueEquals(other.ExportImageTaskId)
            && ImageId.ValueEquals(other.ImageId)
            && RoleName.ValueEquals(other.RoleName)
            && Progress.ValueEquals(other.Progress)
            && S3ExportLocation.ValueEquals(other.S3ExportLocation)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(DiskImageFormat);
        hash.AddValue(ExportImageTaskId);
        hash.AddValue(ImageId);
        hash.AddValue(RoleName);
        hash.AddValue(Progress);
        hash.AddValue(S3ExportLocation);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

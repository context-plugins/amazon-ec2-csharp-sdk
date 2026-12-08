using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionExportImageRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ExportImage";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Token to enable idempotency for export image requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// A description of the image being exported. The maximum length is 255 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The disk image format.
    /// </summary>
    [JsonPropertyName("DiskImageFormat")]
    public required DiskImageFormat DiskImageFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the image.
    /// </summary>
    [JsonPropertyName("ImageId")]
    public required string ImageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("S3ExportLocation")]
    public required ExportTaskS3LocationRequest S3ExportLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the role that grants VM Import/Export permission to export images to your Amazon S3 bucket. If this parameter is not specified, the default role is named 'vmimport'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleName")]
    public string? RoleName { get; init; }

    /// <summary>
    /// The tags to apply to the export image task during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionExportImageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ClientToken.ValueEquals(other.ClientToken)
            && Description.ValueEquals(other.Description)
            && DiskImageFormat.ValueEquals(other.DiskImageFormat)
            && DryRun.ValueEquals(other.DryRun)
            && ImageId.ValueEquals(other.ImageId)
            && S3ExportLocation.ValueEquals(other.S3ExportLocation)
            && RoleName.ValueEquals(other.RoleName)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ClientToken);
        hash.AddValue(Description);
        hash.AddValue(DiskImageFormat);
        hash.AddValue(DryRun);
        hash.AddValue(ImageId);
        hash.AddValue(S3ExportLocation);
        hash.AddValue(RoleName);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

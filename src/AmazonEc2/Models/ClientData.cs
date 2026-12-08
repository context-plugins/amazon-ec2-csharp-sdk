using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ClientData
{
    /// <summary>
    /// A user-defined comment about the disk upload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Comment")]
    public string? Comment { get; init; }

    /// <summary>
    /// The time that the disk upload ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UploadEnd")]
    public DateTimeOffset? UploadEnd { get; init; }

    /// <summary>
    /// The size of the uploaded disk image, in GiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UploadSize")]
    public double? UploadSize { get; init; }

    /// <summary>
    /// The time that the disk upload starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UploadStart")]
    public DateTimeOffset? UploadStart { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

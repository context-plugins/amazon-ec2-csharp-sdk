using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessLogS3DestinationOptions
{
    /// <summary>
    /// Indicates whether logging is enabled.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// The bucket name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BucketName")]
    public string? BucketName { get; init; }

    /// <summary>
    /// The bucket prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Prefix")]
    public string? Prefix { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BucketOwner")]
    public string? BucketOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

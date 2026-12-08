using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DiskImageDetail
{
    /// <summary>
    /// The disk image format.
    /// </summary>
    [JsonPropertyName("Format")]
    public required Format Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the disk image, in GiB.
    /// </summary>
    [JsonPropertyName("Bytes")]
    public required int Bytes { get; init; }

    /// <summary>
    /// A presigned URL for the import manifest stored in Amazon S3 and presented here as an Amazon S3 presigned URL. For information about creating a presigned URL for an Amazon S3 object, read the "Query String Request Authentication Alternative" section of the Authenticating REST Requests topic in the Amazon Simple Storage Service Developer Guide. For information about the import manifest referenced by this API action, see VM Import Manifest.
    /// </summary>
    [JsonPropertyName("ImportManifestUrl")]
    public required string ImportManifestUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

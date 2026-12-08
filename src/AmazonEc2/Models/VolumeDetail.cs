using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VolumeDetail
{
    /// <summary>
    /// The size of the volume, in GiB.
    /// </summary>
    [JsonPropertyName("Size")]
    public required int Size { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

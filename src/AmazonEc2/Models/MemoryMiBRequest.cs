using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record MemoryMiBRequest
{
    /// <summary>
    /// The minimum amount of memory, in MiB. To specify no minimum limit, specify 0.
    /// </summary>
    [JsonPropertyName("Min")]
    public required int Min { get; init; }

    /// <summary>
    /// The maximum amount of memory, in MiB. To specify no maximum limit, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

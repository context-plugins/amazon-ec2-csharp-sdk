using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AcceleratorTotalMemoryMiB
{
    /// <summary>
    /// The minimum amount of accelerator memory, in MiB. If this parameter is not specified, there is no minimum limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Min")]
    public int? Min { get; init; }

    /// <summary>
    /// The maximum amount of accelerator memory, in MiB. If this parameter is not specified, there is no maximum limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

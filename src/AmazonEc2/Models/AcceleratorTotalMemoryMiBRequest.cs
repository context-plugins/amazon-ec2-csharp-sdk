using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AcceleratorTotalMemoryMiBRequest
{
    /// <summary>
    /// The minimum amount of accelerator memory, in MiB. To specify no minimum limit, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Min")]
    public int? Min { get; init; }

    /// <summary>
    /// The maximum amount of accelerator memory, in MiB. To specify no maximum limit, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

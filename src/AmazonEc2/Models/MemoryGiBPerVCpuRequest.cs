using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record MemoryGiBPerVCpuRequest
{
    /// <summary>
    /// The minimum amount of memory per vCPU, in GiB. To specify no minimum limit, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Min")]
    public double? Min { get; init; }

    /// <summary>
    /// The maximum amount of memory per vCPU, in GiB. To specify no maximum limit, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public double? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

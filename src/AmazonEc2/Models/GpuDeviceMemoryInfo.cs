using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GpuDeviceMemoryInfo
{
    /// <summary>
    /// The size of the memory available to the GPU accelerator, in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SizeInMiB")]
    public int? SizeInMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

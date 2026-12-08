using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AttachImageWatermarkResult
{
    /// <summary>
    /// The watermark identifier, in accountId:watermarkName format (for example, 123456789012:approvedAmi).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WatermarkKey")]
    public string? WatermarkKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

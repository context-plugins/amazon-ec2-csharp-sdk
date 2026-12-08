using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record BaselineEbsBandwidthMbps
{
    /// <summary>
    /// The minimum baseline bandwidth, in Mbps. If this parameter is not specified, there is no minimum limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Min")]
    public int? Min { get; init; }

    /// <summary>
    /// The maximum baseline bandwidth, in Mbps. If this parameter is not specified, there is no maximum limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

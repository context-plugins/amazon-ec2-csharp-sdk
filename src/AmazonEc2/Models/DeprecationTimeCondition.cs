using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeprecationTimeCondition
{
    /// <summary>
    /// The maximum number of days that have elapsed since the image was deprecated. When set to 0, no deprecated images are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumDaysSinceDeprecated")]
    public int? MaximumDaysSinceDeprecated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

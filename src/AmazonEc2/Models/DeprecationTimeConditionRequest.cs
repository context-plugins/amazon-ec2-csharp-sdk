using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeprecationTimeConditionRequest
{
    /// <summary>
    /// The maximum number of days that have elapsed since the image was deprecated. Set to 0 to exclude all deprecated images.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumDaysSinceDeprecated")]
    public int? MaximumDaysSinceDeprecated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

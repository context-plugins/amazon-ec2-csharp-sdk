using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreationDateConditionRequest
{
    /// <summary>
    /// The maximum number of days that have elapsed since the image was created. For example, a value of 300 allows images that were created within the last 300 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumDaysSinceCreated")]
    public int? MaximumDaysSinceCreated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

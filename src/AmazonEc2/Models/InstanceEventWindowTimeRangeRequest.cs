using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceEventWindowTimeRangeRequest
{
    /// <summary>
    /// The day on which the time range begins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartWeekDay")]
    public StartWeekDay? StartWeekDay { get; init; }

    /// <summary>
    /// The hour when the time range begins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartHour")]
    public int? StartHour { get; init; }

    /// <summary>
    /// The day on which the time range ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndWeekDay")]
    public EndWeekDay? EndWeekDay { get; init; }

    /// <summary>
    /// The hour when the time range ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndHour")]
    public int? EndHour { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

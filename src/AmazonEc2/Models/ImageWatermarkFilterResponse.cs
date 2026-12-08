using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ImageWatermarkFilterResponse
{
    /// <summary>
    /// The accountId:name of the watermark. Supports wildcards (*, ?).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WatermarkKey")]
    public string? WatermarkKey { get; init; }

    /// <summary>
    /// The Region where the watermark was originally created. Supports wildcards (*, ?).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceImageRegion")]
    public string? SourceImageRegion { get; init; }

    /// <summary>
    /// The maximum number of days that have elapsed since the source image was created. Constraints: Minimum value of 0. Maximum value of 2147483647.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumDaysSinceSourceImageCreated")]
    public int? MaximumDaysSinceSourceImageCreated { get; init; }

    /// <summary>
    /// The maximum number of days that have elapsed since the watermark was attached to the image. Constraints: Minimum value of 0. Maximum value of 2147483647.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumDaysSinceWatermarkCreated")]
    public int? MaximumDaysSinceWatermarkCreated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

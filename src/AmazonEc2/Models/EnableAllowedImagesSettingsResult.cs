using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record EnableAllowedImagesSettingsResult
{
    /// <summary>
    /// Returns enabled or audit-mode if the request succeeds; otherwise, it returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedImagesSettingsState")]
    public AllowedImagesSettingsStateEnableAllowedImagesSettingsResult? AllowedImagesSettingsState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

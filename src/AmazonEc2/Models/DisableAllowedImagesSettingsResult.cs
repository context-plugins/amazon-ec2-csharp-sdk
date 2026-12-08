using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DisableAllowedImagesSettingsResult
{
    /// <summary>
    /// Returns disabled if the request succeeds; otherwise, it returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedImagesSettingsState")]
    public AllowedImagesSettingsState? AllowedImagesSettingsState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

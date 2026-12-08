using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record LaunchTemplateHibernationOptions
{
    /// <summary>
    /// If this parameter is set to true, the instance is enabled for hibernation; otherwise, it is not enabled for hibernation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configured")]
    public bool? Configured { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

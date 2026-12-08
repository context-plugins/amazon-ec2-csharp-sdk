using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ClientRouteEnforcementResponseOptions
{
    /// <summary>
    /// Status of the client route enforcement feature, indicating whether Client Route Enforcement is true (enabled) or false (disabled). Valid values: true | false Default value: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enforced")]
    public bool? Enforced { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

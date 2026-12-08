using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ClientRouteEnforcementOptions
{
    /// <summary>
    /// Enable or disable Client Route Enforcement. The state can either be true (enabled) or false (disabled). The default is false. Valid values: true | false Default value: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enforced")]
    public bool? Enforced { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

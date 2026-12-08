using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LaunchTemplateInstanceMaintenanceOptions
{
    /// <summary>
    /// Disables the automatic recovery behavior of your instance or sets it to default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoRecovery")]
    public AutoRecoveryLaunchTemplateInstanceMaintenanceOptions? AutoRecovery { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

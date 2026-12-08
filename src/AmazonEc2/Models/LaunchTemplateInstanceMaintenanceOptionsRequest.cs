using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LaunchTemplateInstanceMaintenanceOptionsRequest
{
    /// <summary>
    /// Disables the automatic recovery behavior of your instance or sets it to default. For more information, see Simplified automatic recovery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoRecovery")]
    public AutoRecoveryInstanceMaintenanceOptionsRequest? AutoRecovery { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

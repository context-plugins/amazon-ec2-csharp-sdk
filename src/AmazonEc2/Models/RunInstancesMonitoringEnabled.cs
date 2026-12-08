using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RunInstancesMonitoringEnabled
{
    /// <summary>
    /// Indicates whether detailed monitoring is enabled. Otherwise, basic monitoring is enabled.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DisableCapacityManagerResult
{
    /// <summary>
    /// The current status of Capacity Manager after the disable operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerStatus")]
    public CapacityManagerStatus? CapacityManagerStatus { get; init; }

    /// <summary>
    /// Indicates whether Organizations access is enabled. This will be false after disabling Capacity Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationsAccess")]
    public bool? OrganizationsAccess { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record EnableCapacityManagerResult
{
    /// <summary>
    /// The current status of Capacity Manager after the enable operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerStatus")]
    public CapacityManagerStatusEnableCapacityManagerResult? CapacityManagerStatus { get; init; }

    /// <summary>
    /// Indicates whether Organizations access is enabled for cross-account data aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationsAccess")]
    public bool? OrganizationsAccess { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record UpdateCapacityManagerOrganizationsAccessResult
{
    /// <summary>
    /// The current status of Capacity Manager after the update operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerStatus")]
    public CapacityManagerStatusUpdateCapacityManagerOrganizationsAccessResult? CapacityManagerStatus { get; init; }

    /// <summary>
    /// The updated Organizations access setting indicating whether cross-account data aggregation is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationsAccess")]
    public bool? OrganizationsAccess { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

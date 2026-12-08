using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TargetCapacitySpecificationRequest
{
    /// <summary>
    /// The number of units to request, filled using the default target capacity type.
    /// </summary>
    [JsonPropertyName("TotalTargetCapacity")]
    public required int TotalTargetCapacity { get; init; }

    /// <summary>
    /// The number of On-Demand units to request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandTargetCapacity")]
    public int? OnDemandTargetCapacity { get; init; }

    /// <summary>
    /// The number of Spot units to request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotTargetCapacity")]
    public int? SpotTargetCapacity { get; init; }

    /// <summary>
    /// The default target capacity type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultTargetCapacityType")]
    public DefaultTargetCapacityType? DefaultTargetCapacityType { get; init; }

    /// <summary>
    /// The unit for the target capacity. You can specify this parameter only when using attributed-based instance type selection. Default: units (the number of instances)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetCapacityUnitType")]
    public TargetCapacityUnitType? TargetCapacityUnitType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

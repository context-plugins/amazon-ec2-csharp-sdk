using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TargetCapacitySpecification
{
    /// <summary>
    /// The number of units to request, filled the default target capacity type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalTargetCapacity")]
    public int? TotalTargetCapacity { get; init; }

    /// <summary>
    /// The number of On-Demand units to request. If you specify a target capacity for Spot units, you cannot specify a target capacity for On-Demand units.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandTargetCapacity")]
    public int? OnDemandTargetCapacity { get; init; }

    /// <summary>
    /// The maximum number of Spot units to launch. If you specify a target capacity for On-Demand units, you cannot specify a target capacity for Spot units.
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
    /// The unit for the target capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetCapacityUnitType")]
    public TargetCapacityUnitTypeTargetCapacitySpecification? TargetCapacityUnitType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

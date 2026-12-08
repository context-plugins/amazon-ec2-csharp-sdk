using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionGetCapacityManagerSupportabilityScoresRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetCapacityManagerSupportabilityScores";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The capacity market to score.
    /// </summary>
    [JsonPropertyName("MarketType")]
    public required MarketTypeAmazonElasticComputeCloudOperationsApi MarketType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount of capacity that you need, in the unit that you specify for CapacityUnit. Each score is relative to this amount.
    /// </summary>
    [JsonPropertyName("CapacityAmount")]
    public required int CapacityAmount { get; init; }

    /// <summary>
    /// The unit for CapacityAmount.
    /// </summary>
    [JsonPropertyName("CapacityUnit")]
    public required CapacityUnit CapacityUnit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of the Availability Zones to score, such as use1-az1. You can specify Availability Zones in different Regions. You can specify up to 10 Availability Zones.
    /// </summary>
    [JsonPropertyName("CapacityAvailabilityZoneIds")]
    public required IReadOnlyList<string> CapacityAvailabilityZoneIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instance types to score. You can specify up to 50 instance types. Specify either InstanceTypes or InstanceRequirementsWithMetadata, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypes")]
    public IReadOnlyList<string>? InstanceTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRequirementsWithMetadata")]
    public InstanceRequirementsWithMetadataRequest? InstanceRequirementsWithMetadata { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionGetCapacityManagerSupportabilityScoresRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && MarketType.ValueEquals(other.MarketType)
            && CapacityAmount.ValueEquals(other.CapacityAmount)
            && CapacityUnit.ValueEquals(other.CapacityUnit)
            && CapacityAvailabilityZoneIds.ValueEquals(other.CapacityAvailabilityZoneIds)
            && InstanceTypes.ValueEquals(other.InstanceTypes)
            && InstanceRequirementsWithMetadata.ValueEquals(other.InstanceRequirementsWithMetadata)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(MarketType);
        hash.AddValue(CapacityAmount);
        hash.AddValue(CapacityUnit);
        hash.AddValue(CapacityAvailabilityZoneIds);
        hash.AddValue(InstanceTypes);
        hash.AddValue(InstanceRequirementsWithMetadata);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionGetSpotPlacementScoresRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetSpotPlacementScores";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The instance types. We recommend that you specify at least three instance types. If you specify one or two instance types, or specify variations of a single instance type (for example, an m3.xlarge with and without instance storage), the returned placement score will always be low. If you specify InstanceTypes, you can't specify InstanceRequirementsWithMetadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypes")]
    public IReadOnlyList<string>? InstanceTypes { get; init; }

    /// <summary>
    /// The target capacity.
    /// </summary>
    [JsonPropertyName("TargetCapacity")]
    public required int TargetCapacity { get; init; }

    /// <summary>
    /// The unit for the target capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetCapacityUnitType")]
    public TargetCapacityUnitTypeTargetCapacitySpecification? TargetCapacityUnitType { get; init; }

    /// <summary>
    /// Specify true so that the response returns a list of scored Availability Zones. Otherwise, the response returns a list of scored Regions. A list of scored Availability Zones is useful if you want to launch all of your Spot capacity into a single Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SingleAvailabilityZone")]
    public bool? SingleAvailabilityZone { get; init; }

    /// <summary>
    /// The Regions used to narrow down the list of Regions to be scored. Enter the Region code, for example, us-east-1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionNames")]
    public IReadOnlyList<string>? RegionNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRequirementsWithMetadata")]
    public InstanceRequirementsWithMetadataRequest? InstanceRequirementsWithMetadata { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The maximum number of items to return for this request. To get the next page of items, make another request with the token returned in the output. For more information, see Pagination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token returned from a previous paginated request. Pagination continues from the end of the items returned by the previous request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Specify true so that the response returns scores that include Local Zones. Otherwise, the response ignores Local Zones. When you request regional scores, Local Zone capacity counts toward its parent Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeLocalZones")]
    public bool? IncludeLocalZones { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionGetSpotPlacementScoresRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && InstanceTypes.ValueEquals(other.InstanceTypes)
            && TargetCapacity.ValueEquals(other.TargetCapacity)
            && TargetCapacityUnitType.ValueEquals(other.TargetCapacityUnitType)
            && SingleAvailabilityZone.ValueEquals(other.SingleAvailabilityZone)
            && RegionNames.ValueEquals(other.RegionNames)
            && InstanceRequirementsWithMetadata.ValueEquals(other.InstanceRequirementsWithMetadata)
            && DryRun.ValueEquals(other.DryRun)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && IncludeLocalZones.ValueEquals(other.IncludeLocalZones)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(InstanceTypes);
        hash.AddValue(TargetCapacity);
        hash.AddValue(TargetCapacityUnitType);
        hash.AddValue(SingleAvailabilityZone);
        hash.AddValue(RegionNames);
        hash.AddValue(InstanceRequirementsWithMetadata);
        hash.AddValue(DryRun);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(IncludeLocalZones);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

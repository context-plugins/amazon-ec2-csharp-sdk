using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreatePlacementGroupRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreatePlacementGroup";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The number of partitions. Valid only when Strategy is set to partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionCount")]
    public int? PartitionCount { get; init; }

    /// <summary>
    /// The tags to apply to the new placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Determines how placement groups spread instances. Host – You can use host only with Outpost placement groups. Rack – No usage restrictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpreadLevel")]
    public SpreadLevel? SpreadLevel { get; init; }

    /// <summary>
    /// Reserved for future use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkedGroupId")]
    public string? LinkedGroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorRequest? Operator { get; init; }

    /// <summary>
    /// The ID of a parent placement group. Valid only when Strategy is set to cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentGroupId")]
    public string? ParentGroupId { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the operation, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// A name for the placement group. Must be unique within the scope of your account for the Region. Constraints: Up to 255 ASCII characters
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// The placement strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Strategy")]
    public Strategy? Strategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreatePlacementGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && PartitionCount.ValueEquals(other.PartitionCount)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && SpreadLevel.ValueEquals(other.SpreadLevel)
            && LinkedGroupId.ValueEquals(other.LinkedGroupId)
            && Operator.ValueEquals(other.Operator)
            && ParentGroupId.ValueEquals(other.ParentGroupId)
            && DryRun.ValueEquals(other.DryRun)
            && GroupName.ValueEquals(other.GroupName)
            && Strategy.ValueEquals(other.Strategy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(PartitionCount);
        hash.AddValue(TagSpecifications);
        hash.AddValue(SpreadLevel);
        hash.AddValue(LinkedGroupId);
        hash.AddValue(Operator);
        hash.AddValue(ParentGroupId);
        hash.AddValue(DryRun);
        hash.AddValue(GroupName);
        hash.AddValue(Strategy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

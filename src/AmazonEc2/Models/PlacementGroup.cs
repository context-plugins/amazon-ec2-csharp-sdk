using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record PlacementGroup
{
    /// <summary>
    /// The name of the placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// The state of the placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudPlacementGroupApi? State { get; init; }

    /// <summary>
    /// The placement strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Strategy")]
    public Strategy? Strategy { get; init; }

    /// <summary>
    /// The number of partitions. Valid only if strategy is set to partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionCount")]
    public int? PartitionCount { get; init; }

    /// <summary>
    /// The ID of the placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// Any tags applied to the placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupArn")]
    public string? GroupArn { get; init; }

    /// <summary>
    /// The spread level for the placement group. Only Outpost placement groups can be spread across hosts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpreadLevel")]
    public SpreadLevelPlacementGroup? SpreadLevel { get; init; }

    /// <summary>
    /// Reserved for future use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkedGroupId")]
    public string? LinkedGroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    /// <summary>
    /// The ID of the parent placement group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentGroupId")]
    public string? ParentGroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlacementGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GroupName.ValueEquals(other.GroupName)
            && State.ValueEquals(other.State)
            && Strategy.ValueEquals(other.Strategy)
            && PartitionCount.ValueEquals(other.PartitionCount)
            && GroupId.ValueEquals(other.GroupId)
            && Tags.ValueEquals(other.Tags)
            && GroupArn.ValueEquals(other.GroupArn)
            && SpreadLevel.ValueEquals(other.SpreadLevel)
            && LinkedGroupId.ValueEquals(other.LinkedGroupId)
            && Operator.ValueEquals(other.Operator)
            && ParentGroupId.ValueEquals(other.ParentGroupId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GroupName);
        hash.AddValue(State);
        hash.AddValue(Strategy);
        hash.AddValue(PartitionCount);
        hash.AddValue(GroupId);
        hash.AddValue(Tags);
        hash.AddValue(GroupArn);
        hash.AddValue(SpreadLevel);
        hash.AddValue(LinkedGroupId);
        hash.AddValue(Operator);
        hash.AddValue(ParentGroupId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

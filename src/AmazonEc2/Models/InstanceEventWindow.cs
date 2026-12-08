using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceEventWindow
{
    /// <summary>
    /// The ID of the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceEventWindowId")]
    public string? InstanceEventWindowId { get; init; }

    /// <summary>
    /// One or more time ranges defined for the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRanges")]
    public IReadOnlyList<InstanceEventWindowTimeRange>? TimeRanges { get; init; }

    /// <summary>
    /// The name of the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The cron expression defined for the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CronExpression")]
    public string? CronExpression { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationTarget")]
    public InstanceEventWindowAssociationTarget? AssociationTarget { get; init; }

    /// <summary>
    /// The current state of the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudInstanceEventWindowApi? State { get; init; }

    /// <summary>
    /// The instance tags associated with the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceEventWindow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceEventWindowId.ValueEquals(other.InstanceEventWindowId)
            && TimeRanges.ValueEquals(other.TimeRanges)
            && Name.ValueEquals(other.Name)
            && CronExpression.ValueEquals(other.CronExpression)
            && AssociationTarget.ValueEquals(other.AssociationTarget)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceEventWindowId);
        hash.AddValue(TimeRanges);
        hash.AddValue(Name);
        hash.AddValue(CronExpression);
        hash.AddValue(AssociationTarget);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

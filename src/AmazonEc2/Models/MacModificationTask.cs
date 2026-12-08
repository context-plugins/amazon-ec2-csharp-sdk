using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record MacModificationTask
{
    /// <summary>
    /// The ID of the Amazon EC2 Mac instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The ID of task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacModificationTaskId")]
    public string? MacModificationTaskId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacSystemIntegrityProtectionConfig")]
    public MacSystemIntegrityProtectionConfiguration? MacSystemIntegrityProtectionConfig { get; init; }

    /// <summary>
    /// The date and time the task was created, in the UTC timezone (YYYY-MM-DDThh:mm:ss.sssZ).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The tags assigned to the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The state of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskState")]
    public TaskState? TaskState { get; init; }

    /// <summary>
    /// The type of task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskType")]
    public TaskType? TaskType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MacModificationTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && MacModificationTaskId.ValueEquals(other.MacModificationTaskId)
            && MacSystemIntegrityProtectionConfig.ValueEquals(other.MacSystemIntegrityProtectionConfig)
            && StartTime.ValueEquals(other.StartTime)
            && Tags.ValueEquals(other.Tags)
            && TaskState.ValueEquals(other.TaskState)
            && TaskType.ValueEquals(other.TaskType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(MacModificationTaskId);
        hash.AddValue(MacSystemIntegrityProtectionConfig);
        hash.AddValue(StartTime);
        hash.AddValue(Tags);
        hash.AddValue(TaskState);
        hash.AddValue(TaskType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

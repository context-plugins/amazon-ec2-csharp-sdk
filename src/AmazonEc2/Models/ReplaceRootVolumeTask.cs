using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ReplaceRootVolumeTask
{
    /// <summary>
    /// The ID of the root volume replacement task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplaceRootVolumeTaskId")]
    public string? ReplaceRootVolumeTaskId { get; init; }

    /// <summary>
    /// The ID of the instance for which the root volume replacement task was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The state of the task. The task can be in one of the following states: pending - the replacement volume is being created. in-progress - the original volume is being detached and the replacement volume is being attached. succeeded - the replacement volume has been successfully attached to the instance and the instance is available. failing - the replacement task is in the process of failing. failed - the replacement task has failed but the original root volume is still attached. failing-detached - the replacement task is in the process of failing. The instance might have no root volume attached
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskState")]
    public TaskStateReplaceRootVolumeTask? TaskState { get; init; }

    /// <summary>
    /// The time the task was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// The time the task completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompleteTime")]
    public string? CompleteTime { get; init; }

    /// <summary>
    /// The tags assigned to the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the AMI used to create the replacement root volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The ID of the snapshot used to create the replacement root volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// Indicates whether the original root volume is to be deleted after the root volume replacement task completes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteReplacedRootVolume")]
    public bool? DeleteReplacedRootVolume { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplaceRootVolumeTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplaceRootVolumeTaskId.ValueEquals(other.ReplaceRootVolumeTaskId)
            && InstanceId.ValueEquals(other.InstanceId)
            && TaskState.ValueEquals(other.TaskState)
            && StartTime.ValueEquals(other.StartTime)
            && CompleteTime.ValueEquals(other.CompleteTime)
            && Tags.ValueEquals(other.Tags)
            && ImageId.ValueEquals(other.ImageId)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && DeleteReplacedRootVolume.ValueEquals(other.DeleteReplacedRootVolume)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplaceRootVolumeTaskId);
        hash.AddValue(InstanceId);
        hash.AddValue(TaskState);
        hash.AddValue(StartTime);
        hash.AddValue(CompleteTime);
        hash.AddValue(Tags);
        hash.AddValue(ImageId);
        hash.AddValue(SnapshotId);
        hash.AddValue(DeleteReplacedRootVolume);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

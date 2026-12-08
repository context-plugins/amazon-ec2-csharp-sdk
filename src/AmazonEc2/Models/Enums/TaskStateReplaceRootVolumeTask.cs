using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the task. The task can be in one of the following states: pending - the replacement volume is being created. in-progress - the original volume is being detached and the replacement volume is being attached. succeeded - the replacement volume has been successfully attached to the instance and the instance is available. failing - the replacement task is in the process of failing. failed - the replacement task has failed but the original root volume is still attached. failing-detached - the replacement task is in the process of failing. The instance might have no root volume attached
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskStateReplaceRootVolumeTask>))]
public sealed class TaskStateReplaceRootVolumeTask : OpenStringEnum<TaskStateReplaceRootVolumeTask>
{
    private TaskStateReplaceRootVolumeTask(string value) : base(value)
    {
    }

    public static readonly TaskStateReplaceRootVolumeTask Pending = new("pending");

    public static readonly TaskStateReplaceRootVolumeTask InProgress = new("in-progress");

    public static readonly TaskStateReplaceRootVolumeTask Failing = new("failing");

    public static readonly TaskStateReplaceRootVolumeTask Succeeded = new("succeeded");

    public static readonly TaskStateReplaceRootVolumeTask Failed = new("failed");

    public static readonly TaskStateReplaceRootVolumeTask FailedDetached = new("failed-detached");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onFailing,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onFailedDetached,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failing => onFailing(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == FailedDetached => onFailedDetached(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onFailing,
        Action onSucceeded,
        Action onFailed,
        Action onFailedDetached,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Failing) onFailing();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == FailedDetached) onFailedDetached();
        else otherwise(Value);
    }
}

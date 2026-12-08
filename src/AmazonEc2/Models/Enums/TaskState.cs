using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskState>))]
public sealed class TaskState : OpenStringEnum<TaskState>
{
    private TaskState(string value) : base(value)
    {
    }

    public static readonly TaskState Successful = new("successful");

    public static readonly TaskState Failed = new("failed");

    public static readonly TaskState InProgress = new("in-progress");

    public static readonly TaskState Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccessful,
        Action onFailed,
        Action onInProgress,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}

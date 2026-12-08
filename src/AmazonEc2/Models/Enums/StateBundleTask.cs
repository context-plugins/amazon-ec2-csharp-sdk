using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateBundleTask>))]
public sealed class StateBundleTask : OpenStringEnum<StateBundleTask>
{
    private StateBundleTask(string value) : base(value)
    {
    }

    public static readonly StateBundleTask Pending = new("pending");

    public static readonly StateBundleTask WaitingForShutdown = new("waiting-for-shutdown");

    public static readonly StateBundleTask Bundling = new("bundling");

    public static readonly StateBundleTask Storing = new("storing");

    public static readonly StateBundleTask Cancelling = new("cancelling");

    public static readonly StateBundleTask Complete = new("complete");

    public static readonly StateBundleTask Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onWaitingForShutdown,
        Func<TResult> onBundling,
        Func<TResult> onStoring,
        Func<TResult> onCancelling,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == WaitingForShutdown => onWaitingForShutdown(),
            _ when this == Bundling => onBundling(),
            _ when this == Storing => onStoring(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onWaitingForShutdown,
        Action onBundling,
        Action onStoring,
        Action onCancelling,
        Action onComplete,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == WaitingForShutdown) onWaitingForShutdown();
        else if (this == Bundling) onBundling();
        else if (this == Storing) onStoring();
        else if (this == Cancelling) onCancelling();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

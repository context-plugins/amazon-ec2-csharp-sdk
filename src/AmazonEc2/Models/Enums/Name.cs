using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name Pending = new("pending");

    public static readonly Name Running = new("running");

    public static readonly Name ShuttingDown = new("shutting-down");

    public static readonly Name Terminated = new("terminated");

    public static readonly Name Stopping = new("stopping");

    public static readonly Name Stopped = new("stopped");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onShuttingDown,
        Func<TResult> onTerminated,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == ShuttingDown => onShuttingDown(),
            _ when this == Terminated => onTerminated(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onRunning,
        Action onShuttingDown,
        Action onTerminated,
        Action onStopping,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == ShuttingDown) onShuttingDown();
        else if (this == Terminated) onTerminated();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}

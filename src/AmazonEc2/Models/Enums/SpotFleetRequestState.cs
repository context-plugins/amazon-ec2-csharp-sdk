using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Spot Fleet request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpotFleetRequestState>))]
public sealed class SpotFleetRequestState : OpenStringEnum<SpotFleetRequestState>
{
    private SpotFleetRequestState(string value) : base(value)
    {
    }

    public static readonly SpotFleetRequestState Submitted = new("submitted");

    public static readonly SpotFleetRequestState Active = new("active");

    public static readonly SpotFleetRequestState Cancelled = new("cancelled");

    public static readonly SpotFleetRequestState Failed = new("failed");

    public static readonly SpotFleetRequestState CancelledRunning = new("cancelled_running");

    public static readonly SpotFleetRequestState CancelledTerminating = new("cancelled_terminating");

    public static readonly SpotFleetRequestState Modifying = new("modifying");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onActive,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onCancelledRunning,
        Func<TResult> onCancelledTerminating,
        Func<TResult> onModifying,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Active => onActive(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == CancelledRunning => onCancelledRunning(),
            _ when this == CancelledTerminating => onCancelledTerminating(),
            _ when this == Modifying => onModifying(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onActive,
        Action onCancelled,
        Action onFailed,
        Action onCancelledRunning,
        Action onCancelledTerminating,
        Action onModifying,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Active) onActive();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == CancelledRunning) onCancelledRunning();
        else if (this == CancelledTerminating) onCancelledTerminating();
        else if (this == Modifying) onModifying();
        else otherwise(Value);
    }
}

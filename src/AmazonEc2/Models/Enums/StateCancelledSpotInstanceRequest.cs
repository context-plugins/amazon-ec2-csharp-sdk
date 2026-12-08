using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Spot Instance request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCancelledSpotInstanceRequest>))]
public sealed class StateCancelledSpotInstanceRequest : OpenStringEnum<StateCancelledSpotInstanceRequest>
{
    private StateCancelledSpotInstanceRequest(string value) : base(value)
    {
    }

    public static readonly StateCancelledSpotInstanceRequest Active = new("active");

    public static readonly StateCancelledSpotInstanceRequest Open = new("open");

    public static readonly StateCancelledSpotInstanceRequest Closed = new("closed");

    public static readonly StateCancelledSpotInstanceRequest Cancelled = new("cancelled");

    public static readonly StateCancelledSpotInstanceRequest Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onOpen,
        Func<TResult> onClosed,
        Func<TResult> onCancelled,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onOpen,
        Action onClosed,
        Action onCancelled,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else if (this == Cancelled) onCancelled();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}

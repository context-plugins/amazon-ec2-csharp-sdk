using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Spot Instance request. Spot request status information helps track your Spot Instance requests. For more information, see Spot request status in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateSpotInstanceRequest>))]
public sealed class StateSpotInstanceRequest : OpenStringEnum<StateSpotInstanceRequest>
{
    private StateSpotInstanceRequest(string value) : base(value)
    {
    }

    public static readonly StateSpotInstanceRequest Open = new("open");

    public static readonly StateSpotInstanceRequest Active = new("active");

    public static readonly StateSpotInstanceRequest Closed = new("closed");

    public static readonly StateSpotInstanceRequest Cancelled = new("cancelled");

    public static readonly StateSpotInstanceRequest Failed = new("failed");

    public static readonly StateSpotInstanceRequest Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onActive,
        Func<TResult> onClosed,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Active => onActive(),
            _ when this == Closed => onClosed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen,
        Action onActive,
        Action onClosed,
        Action onCancelled,
        Action onFailed,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Active) onActive();
        else if (this == Closed) onClosed();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}

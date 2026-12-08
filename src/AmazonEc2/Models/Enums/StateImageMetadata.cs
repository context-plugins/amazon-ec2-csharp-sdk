using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the AMI. If the state is available, the AMI is successfully registered and can be used to launch an instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateImageMetadata>))]
public sealed class StateImageMetadata : OpenStringEnum<StateImageMetadata>
{
    private StateImageMetadata(string value) : base(value)
    {
    }

    public static readonly StateImageMetadata Pending = new("pending");

    public static readonly StateImageMetadata Available = new("available");

    public static readonly StateImageMetadata Invalid = new("invalid");

    public static readonly StateImageMetadata Deregistered = new("deregistered");

    public static readonly StateImageMetadata Transient = new("transient");

    public static readonly StateImageMetadata Failed = new("failed");

    public static readonly StateImageMetadata Error = new("error");

    public static readonly StateImageMetadata Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onInvalid,
        Func<TResult> onDeregistered,
        Func<TResult> onTransient,
        Func<TResult> onFailed,
        Func<TResult> onError,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Invalid => onInvalid(),
            _ when this == Deregistered => onDeregistered(),
            _ when this == Transient => onTransient(),
            _ when this == Failed => onFailed(),
            _ when this == Error => onError(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onInvalid,
        Action onDeregistered,
        Action onTransient,
        Action onFailed,
        Action onError,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Invalid) onInvalid();
        else if (this == Deregistered) onDeregistered();
        else if (this == Transient) onTransient();
        else if (this == Failed) onFailed();
        else if (this == Error) onError();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}

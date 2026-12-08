using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attachment state of the volume.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVolumeAttachment>))]
public sealed class StateVolumeAttachment : OpenStringEnum<StateVolumeAttachment>
{
    private StateVolumeAttachment(string value) : base(value)
    {
    }

    public static readonly StateVolumeAttachment Attaching = new("attaching");

    public static readonly StateVolumeAttachment Attached = new("attached");

    public static readonly StateVolumeAttachment Detaching = new("detaching");

    public static readonly StateVolumeAttachment Detached = new("detached");

    public static readonly StateVolumeAttachment Busy = new("busy");

    public TResult Match<TResult>(Func<TResult> onAttaching,
        Func<TResult> onAttached,
        Func<TResult> onDetaching,
        Func<TResult> onDetached,
        Func<TResult> onBusy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Attaching => onAttaching(),
            _ when this == Attached => onAttached(),
            _ when this == Detaching => onDetaching(),
            _ when this == Detached => onDetached(),
            _ when this == Busy => onBusy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttaching,
        Action onAttached,
        Action onDetaching,
        Action onDetached,
        Action onBusy,
        Action<string> otherwise)
    {
        if (this == Attaching) onAttaching();
        else if (this == Attached) onAttached();
        else if (this == Detaching) onDetaching();
        else if (this == Detached) onDetached();
        else if (this == Busy) onBusy();
        else otherwise(Value);
    }
}

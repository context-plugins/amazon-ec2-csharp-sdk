using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the volume.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVolumeRecycleBinInfo>))]
public sealed class StateVolumeRecycleBinInfo : OpenStringEnum<StateVolumeRecycleBinInfo>
{
    private StateVolumeRecycleBinInfo(string value) : base(value)
    {
    }

    public static readonly StateVolumeRecycleBinInfo Creating = new("creating");

    public static readonly StateVolumeRecycleBinInfo Available = new("available");

    public static readonly StateVolumeRecycleBinInfo InUse = new("in-use");

    public static readonly StateVolumeRecycleBinInfo Deleting = new("deleting");

    public static readonly StateVolumeRecycleBinInfo Deleted = new("deleted");

    public static readonly StateVolumeRecycleBinInfo Error = new("error");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onInUse,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == InUse => onInUse(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onInUse,
        Action onDeleting,
        Action onDeleted,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == InUse) onInUse();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}

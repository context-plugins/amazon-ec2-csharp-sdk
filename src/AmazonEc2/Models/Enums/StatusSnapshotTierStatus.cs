using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSnapshotTierStatus>))]
public sealed class StatusSnapshotTierStatus : OpenStringEnum<StatusSnapshotTierStatus>
{
    private StatusSnapshotTierStatus(string value) : base(value)
    {
    }

    public static readonly StatusSnapshotTierStatus Pending = new("pending");

    public static readonly StatusSnapshotTierStatus Completed = new("completed");

    public static readonly StatusSnapshotTierStatus Error = new("error");

    public static readonly StatusSnapshotTierStatus Recoverable = new("recoverable");

    public static readonly StatusSnapshotTierStatus Recovering = new("recovering");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onCompleted,
        Func<TResult> onError,
        Func<TResult> onRecoverable,
        Func<TResult> onRecovering,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Completed => onCompleted(),
            _ when this == Error => onError(),
            _ when this == Recoverable => onRecoverable(),
            _ when this == Recovering => onRecovering(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onCompleted,
        Action onError,
        Action onRecoverable,
        Action onRecovering,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Completed) onCompleted();
        else if (this == Error) onError();
        else if (this == Recoverable) onRecoverable();
        else if (this == Recovering) onRecovering();
        else otherwise(Value);
    }
}

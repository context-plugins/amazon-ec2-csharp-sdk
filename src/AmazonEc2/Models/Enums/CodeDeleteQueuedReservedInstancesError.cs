using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeDeleteQueuedReservedInstancesError>))]
public sealed class CodeDeleteQueuedReservedInstancesError : OpenStringEnum<CodeDeleteQueuedReservedInstancesError>
{
    private CodeDeleteQueuedReservedInstancesError(string value) : base(value)
    {
    }

    public static readonly CodeDeleteQueuedReservedInstancesError ReservedInstancesIdInvalid = new(
        "reserved-instances-id-invalid");

    public static readonly CodeDeleteQueuedReservedInstancesError ReservedInstancesNotInQueuedState = new(
        "reserved-instances-not-in-queued-state");

    public static readonly CodeDeleteQueuedReservedInstancesError UnexpectedError = new("unexpected-error");

    public TResult Match<TResult>(Func<TResult> onReservedInstancesIdInvalid,
        Func<TResult> onReservedInstancesNotInQueuedState,
        Func<TResult> onUnexpectedError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReservedInstancesIdInvalid => onReservedInstancesIdInvalid(),
            _ when this == ReservedInstancesNotInQueuedState => onReservedInstancesNotInQueuedState(),
            _ when this == UnexpectedError => onUnexpectedError(),
            _ => otherwise(Value)
        };

    public void Match(Action onReservedInstancesIdInvalid,
        Action onReservedInstancesNotInQueuedState,
        Action onUnexpectedError,
        Action<string> otherwise)
    {
        if (this == ReservedInstancesIdInvalid) onReservedInstancesIdInvalid();
        else if (this == ReservedInstancesNotInQueuedState) onReservedInstancesNotInQueuedState();
        else if (this == UnexpectedError) onUnexpectedError();
        else otherwise(Value);
    }
}

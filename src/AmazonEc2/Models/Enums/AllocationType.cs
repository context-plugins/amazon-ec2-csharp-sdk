using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The usage type. used indicates that the instance capacity is in use by instances that are running in the Capacity Reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationType>))]
public sealed class AllocationType : OpenStringEnum<AllocationType>
{
    private AllocationType(string value) : base(value)
    {
    }

    public static readonly AllocationType Used = new("used");

    public static readonly AllocationType Future = new("future");

    public static readonly AllocationType Cancelling = new("cancelling");

    public TResult Match<TResult>(Func<TResult> onUsed,
        Func<TResult> onFuture,
        Func<TResult> onCancelling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Used => onUsed(),
            _ when this == Future => onFuture(),
            _ when this == Cancelling => onCancelling(),
            _ => otherwise(Value)
        };

    public void Match(Action onUsed, Action onFuture, Action onCancelling, Action<string> otherwise)
    {
        if (this == Used) onUsed();
        else if (this == Future) onFuture();
        else if (this == Cancelling) onCancelling();
        else otherwise(Value);
    }
}

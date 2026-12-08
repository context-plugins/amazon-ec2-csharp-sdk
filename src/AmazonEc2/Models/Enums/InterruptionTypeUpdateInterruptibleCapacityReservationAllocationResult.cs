using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The interruption type for the interruptible reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterruptionTypeUpdateInterruptibleCapacityReservationAllocationResult>))]
public sealed class InterruptionTypeUpdateInterruptibleCapacityReservationAllocationResult : OpenStringEnum<InterruptionTypeUpdateInterruptibleCapacityReservationAllocationResult>
{
    private InterruptionTypeUpdateInterruptibleCapacityReservationAllocationResult(string value) : base(value)
    {
    }

    public static readonly InterruptionTypeUpdateInterruptibleCapacityReservationAllocationResult Adhoc = new("adhoc");

    public TResult Match<TResult>(Func<TResult> onAdhoc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Adhoc => onAdhoc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdhoc, Action<string> otherwise)
    {
        if (this == Adhoc) onAdhoc();
        else otherwise(Value);
    }
}

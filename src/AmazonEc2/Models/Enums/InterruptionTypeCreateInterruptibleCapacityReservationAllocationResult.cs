using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of interruption applied to the interruptible reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterruptionTypeCreateInterruptibleCapacityReservationAllocationResult>))]
public sealed class InterruptionTypeCreateInterruptibleCapacityReservationAllocationResult : OpenStringEnum<InterruptionTypeCreateInterruptibleCapacityReservationAllocationResult>
{
    private InterruptionTypeCreateInterruptibleCapacityReservationAllocationResult(string value) : base(value)
    {
    }

    public static readonly InterruptionTypeCreateInterruptibleCapacityReservationAllocationResult Adhoc = new("adhoc");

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

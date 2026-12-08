using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the request. For more information, see View billing assignment requests for a shared Amazon EC2 Capacity Reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCapacityReservationBillingRequest>))]
public sealed class StatusCapacityReservationBillingRequest : OpenStringEnum<StatusCapacityReservationBillingRequest>
{
    private StatusCapacityReservationBillingRequest(string value) : base(value)
    {
    }

    public static readonly StatusCapacityReservationBillingRequest Pending = new("pending");

    public static readonly StatusCapacityReservationBillingRequest Accepted = new("accepted");

    public static readonly StatusCapacityReservationBillingRequest Rejected = new("rejected");

    public static readonly StatusCapacityReservationBillingRequest Cancelled = new("cancelled");

    public static readonly StatusCapacityReservationBillingRequest Revoked = new("revoked");

    public static readonly StatusCapacityReservationBillingRequest Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAccepted,
        Func<TResult> onRejected,
        Func<TResult> onCancelled,
        Func<TResult> onRevoked,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Accepted => onAccepted(),
            _ when this == Rejected => onRejected(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Revoked => onRevoked(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAccepted,
        Action onRejected,
        Action onCancelled,
        Action onRevoked,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Accepted) onAccepted();
        else if (this == Rejected) onRejected();
        else if (this == Cancelled) onCancelled();
        else if (this == Revoked) onRevoked();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}

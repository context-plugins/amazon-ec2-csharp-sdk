using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specify one of the following: odcr-owner - If you are the Capacity Reservation owner, specify this value to view requests that you have initiated. Not supported with the requested-by filter. unused-reservation-billing-owner - If you are the consumer account, specify this value to view requests that have been sent to you. Not supported with the unused-reservation-billing-owner filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Role>))]
public sealed class Role : OpenStringEnum<Role>
{
    private Role(string value) : base(value)
    {
    }

    public static readonly Role OdcrOwner = new("odcr-owner");

    public static readonly Role UnusedReservationBillingOwner = new("unused-reservation-billing-owner");

    public TResult Match<TResult>(Func<TResult> onOdcrOwner,
        Func<TResult> onUnusedReservationBillingOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OdcrOwner => onOdcrOwner(),
            _ when this == UnusedReservationBillingOwner => onUnusedReservationBillingOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onOdcrOwner, Action onUnusedReservationBillingOwner, Action<string> otherwise)
    {
        if (this == OdcrOwner) onOdcrOwner();
        else if (this == UnusedReservationBillingOwner) onUnusedReservationBillingOwner();
        else otherwise(Value);
    }
}

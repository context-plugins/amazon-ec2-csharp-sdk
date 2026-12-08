using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the Capacity Reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyCapacityReservationInfo>))]
public sealed class TenancyCapacityReservationInfo : OpenStringEnum<TenancyCapacityReservationInfo>
{
    private TenancyCapacityReservationInfo(string value) : base(value)
    {
    }

    public static readonly TenancyCapacityReservationInfo Default = new("default");

    public static readonly TenancyCapacityReservationInfo Dedicated = new("dedicated");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onDedicated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Dedicated => onDedicated(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onDedicated, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Dedicated) onDedicated();
        else otherwise(Value);
    }
}

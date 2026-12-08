using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the tenancy of Capacity Reservation Fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyCreateCapacityReservationFleetResult>))]
public sealed class TenancyCreateCapacityReservationFleetResult : OpenStringEnum<TenancyCreateCapacityReservationFleetResult>
{
    private TenancyCreateCapacityReservationFleetResult(string value) : base(value)
    {
    }

    public static readonly TenancyCreateCapacityReservationFleetResult Default = new("default");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else otherwise(Value);
    }
}

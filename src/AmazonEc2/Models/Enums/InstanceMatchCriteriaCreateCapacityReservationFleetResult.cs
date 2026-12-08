using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The instance matching criteria for the Capacity Reservation Fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceMatchCriteriaCreateCapacityReservationFleetResult>))]
public sealed class InstanceMatchCriteriaCreateCapacityReservationFleetResult : OpenStringEnum<InstanceMatchCriteriaCreateCapacityReservationFleetResult>
{
    private InstanceMatchCriteriaCreateCapacityReservationFleetResult(string value) : base(value)
    {
    }

    public static readonly InstanceMatchCriteriaCreateCapacityReservationFleetResult Open = new("open");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else otherwise(Value);
    }
}

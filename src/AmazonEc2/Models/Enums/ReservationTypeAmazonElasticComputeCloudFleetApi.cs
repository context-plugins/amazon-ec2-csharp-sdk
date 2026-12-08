using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReservationTypeAmazonElasticComputeCloudFleetApi>))]
public sealed class ReservationTypeAmazonElasticComputeCloudFleetApi : OpenStringEnum<ReservationTypeAmazonElasticComputeCloudFleetApi>
{
    private ReservationTypeAmazonElasticComputeCloudFleetApi(string value) : base(value)
    {
    }

    public static readonly ReservationTypeAmazonElasticComputeCloudFleetApi OnDemandCapacityReservation = new(
        "on-demand-capacity-reservation");

    public static readonly ReservationTypeAmazonElasticComputeCloudFleetApi CapacityBlock = new("capacity-block");

    public static readonly ReservationTypeAmazonElasticComputeCloudFleetApi InterruptibleCapacityReservation = new(
        "interruptible-capacity-reservation");

    public TResult Match<TResult>(Func<TResult> onOnDemandCapacityReservation,
        Func<TResult> onCapacityBlock,
        Func<TResult> onInterruptibleCapacityReservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemandCapacityReservation => onOnDemandCapacityReservation(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ when this == InterruptibleCapacityReservation => onInterruptibleCapacityReservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemandCapacityReservation,
        Action onCapacityBlock,
        Action onInterruptibleCapacityReservation,
        Action<string> otherwise)
    {
        if (this == OnDemandCapacityReservation) onOnDemandCapacityReservation();
        else if (this == CapacityBlock) onCapacityBlock();
        else if (this == InterruptibleCapacityReservation) onInterruptibleCapacityReservation();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the type of instance launches that the Capacity Reservation Fleet accepts. All Capacity Reservations in the Fleet inherit this instance matching criteria. Currently, Capacity Reservation Fleets support open instance matching criteria only. This means that instances that have matching attributes (instance type, platform, and Availability Zone) run in the Capacity Reservations automatically. Instances do not need to explicitly target a Capacity Reservation Fleet to use its reserved capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceMatchCriteriaAmazonElasticComputeCloudCapacityReservationFleetApi>))]
public sealed class InstanceMatchCriteriaAmazonElasticComputeCloudCapacityReservationFleetApi : OpenStringEnum<InstanceMatchCriteriaAmazonElasticComputeCloudCapacityReservationFleetApi>
{
    private InstanceMatchCriteriaAmazonElasticComputeCloudCapacityReservationFleetApi(string value) : base(value)
    {
    }

    public static readonly InstanceMatchCriteriaAmazonElasticComputeCloudCapacityReservationFleetApi Open = new("open");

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

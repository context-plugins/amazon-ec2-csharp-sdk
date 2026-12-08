using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the instance's Capacity Reservation preferences. Possible preferences include: capacity-reservations-only - The instance will only run in a Capacity Reservation or Capacity Reservation group. If capacity isn't available, the instance will fail to launch. open - The instance can run in any open Capacity Reservation that has matching attributes (instance type, platform, Availability Zone, tenancy). none - The instance avoids running in a Capacity Reservation even if one is available. The instance runs in On-Demand capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityReservationPreferenceAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class CapacityReservationPreferenceAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<CapacityReservationPreferenceAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private CapacityReservationPreferenceAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly CapacityReservationPreferenceAmazonElasticComputeCloudLaunchTemplateVersionApi CapacityReservationsOnly = new(
        "capacity-reservations-only");

    public static readonly CapacityReservationPreferenceAmazonElasticComputeCloudLaunchTemplateVersionApi Open = new(
        "open");

    public static readonly CapacityReservationPreferenceAmazonElasticComputeCloudLaunchTemplateVersionApi None = new(
        "none");

    public TResult Match<TResult>(Func<TResult> onCapacityReservationsOnly,
        Func<TResult> onOpen,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityReservationsOnly => onCapacityReservationsOnly(),
            _ when this == Open => onOpen(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityReservationsOnly, Action onOpen, Action onNone, Action<string> otherwise)
    {
        if (this == CapacityReservationsOnly) onCapacityReservationsOnly();
        else if (this == Open) onOpen();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}

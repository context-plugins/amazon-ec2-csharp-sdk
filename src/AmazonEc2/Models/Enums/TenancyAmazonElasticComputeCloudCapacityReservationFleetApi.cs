using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the Capacity Reservation Fleet. Tenancies include: default - The Capacity Reservation Fleet is created on hardware that is shared with other Amazon Web Services accounts. dedicated - The Capacity Reservation Fleet is created on single-tenant hardware that is dedicated to a single Amazon Web Services account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyAmazonElasticComputeCloudCapacityReservationFleetApi>))]
public sealed class TenancyAmazonElasticComputeCloudCapacityReservationFleetApi : OpenStringEnum<TenancyAmazonElasticComputeCloudCapacityReservationFleetApi>
{
    private TenancyAmazonElasticComputeCloudCapacityReservationFleetApi(string value) : base(value)
    {
    }

    public static readonly TenancyAmazonElasticComputeCloudCapacityReservationFleetApi Default = new("default");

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

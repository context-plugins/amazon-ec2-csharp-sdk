using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of reservation. The reservation type determines how the reserved IP addresses are assigned to resources. prefix - Amazon Web Services assigns the reserved IP addresses to network interfaces. explicit - You assign the reserved IP addresses to network interfaces.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationTypeAmazonElasticComputeCloudSubnetCidrReservationApi>))]
public sealed class ReservationTypeAmazonElasticComputeCloudSubnetCidrReservationApi : OpenStringEnum<ReservationTypeAmazonElasticComputeCloudSubnetCidrReservationApi>
{
    private ReservationTypeAmazonElasticComputeCloudSubnetCidrReservationApi(string value) : base(value)
    {
    }

    public static readonly ReservationTypeAmazonElasticComputeCloudSubnetCidrReservationApi Prefix = new("prefix");

    public static readonly ReservationTypeAmazonElasticComputeCloudSubnetCidrReservationApi Explicit = new("explicit");

    public TResult Match<TResult>(Func<TResult> onPrefix, Func<TResult> onExplicit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Prefix => onPrefix(),
            _ when this == Explicit => onExplicit(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrefix, Action onExplicit, Action<string> otherwise)
    {
        if (this == Prefix) onPrefix();
        else if (this == Explicit) onExplicit();
        else otherwise(Value);
    }
}

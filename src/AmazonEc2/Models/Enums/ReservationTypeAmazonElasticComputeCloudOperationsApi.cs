using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of capacity reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationTypeAmazonElasticComputeCloudOperationsApi>))]
public sealed class ReservationTypeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<ReservationTypeAmazonElasticComputeCloudOperationsApi>
{
    private ReservationTypeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly ReservationTypeAmazonElasticComputeCloudOperationsApi CapacityBlock = new("capacity-block");

    public static readonly ReservationTypeAmazonElasticComputeCloudOperationsApi Odcr = new("odcr");

    public TResult Match<TResult>(Func<TResult> onCapacityBlock,
        Func<TResult> onOdcr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityBlock => onCapacityBlock(),
            _ when this == Odcr => onOdcr(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityBlock, Action onOdcr, Action<string> otherwise)
    {
        if (this == CapacityBlock) onCapacityBlock();
        else if (this == Odcr) onOdcr();
        else otherwise(Value);
    }
}

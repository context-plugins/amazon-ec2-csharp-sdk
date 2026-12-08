using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Required for future-dated Capacity Reservations only. To create a Capacity Reservation for immediate use, omit this parameter. Indicates that the requested capacity will be delivered in addition to any running instances or reserved capacity that you have in your account at the requested date and time. The only supported value is incremental.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryPreferenceVariantApisep>))]
public sealed class DeliveryPreferenceVariantApisep : OpenStringEnum<DeliveryPreferenceVariantApisep>
{
    private DeliveryPreferenceVariantApisep(string value) : base(value)
    {
    }

    public static readonly DeliveryPreferenceVariantApisep Fixed = new("fixed");

    public static readonly DeliveryPreferenceVariantApisep Incremental = new("incremental");

    public TResult Match<TResult>(Func<TResult> onFixed,
        Func<TResult> onIncremental,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fixed => onFixed(),
            _ when this == Incremental => onIncremental(),
            _ => otherwise(Value)
        };

    public void Match(Action onFixed, Action onIncremental, Action<string> otherwise)
    {
        if (this == Fixed) onFixed();
        else if (this == Incremental) onIncremental();
        else otherwise(Value);
    }
}

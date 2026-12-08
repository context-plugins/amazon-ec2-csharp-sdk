using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The delivery method for a future-dated Capacity Reservation. incremental indicates that the requested capacity is delivered in addition to any running instances and reserved capacity that you have in your account at the requested date and time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryPreference>))]
public sealed class DeliveryPreference : OpenStringEnum<DeliveryPreference>
{
    private DeliveryPreference(string value) : base(value)
    {
    }

    public static readonly DeliveryPreference Fixed = new("fixed");

    public static readonly DeliveryPreference Incremental = new("incremental");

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

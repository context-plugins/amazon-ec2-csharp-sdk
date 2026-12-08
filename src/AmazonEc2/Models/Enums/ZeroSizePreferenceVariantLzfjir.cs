using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies the updated behavior for the interruptible Capacity Reservation when you reduce its allocation to zero instances. Specify retain to keep the interruptible Capacity Reservation active at zero capacity so that you can allocate instances to it again later. Specify default to cancel the interruptible Capacity Reservation and return the capacity to your source Capacity Reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ZeroSizePreferenceVariantLzfjir>))]
public sealed class ZeroSizePreferenceVariantLzfjir : OpenStringEnum<ZeroSizePreferenceVariantLzfjir>
{
    private ZeroSizePreferenceVariantLzfjir(string value) : base(value)
    {
    }

    public static readonly ZeroSizePreferenceVariantLzfjir Retain = new("retain");

    public static readonly ZeroSizePreferenceVariantLzfjir Default = new("default");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action onDefault, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}

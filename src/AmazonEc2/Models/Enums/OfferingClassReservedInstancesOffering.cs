using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// If convertible it can be exchanged for Reserved Instances of the same or higher monetary value, with different configurations. If standard, it is not possible to perform an exchange.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OfferingClassReservedInstancesOffering>))]
public sealed class OfferingClassReservedInstancesOffering : OpenStringEnum<OfferingClassReservedInstancesOffering>
{
    private OfferingClassReservedInstancesOffering(string value) : base(value)
    {
    }

    public static readonly OfferingClassReservedInstancesOffering Standard = new("standard");

    public static readonly OfferingClassReservedInstancesOffering Convertible = new("convertible");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onConvertible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Convertible => onConvertible(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onConvertible, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Convertible) onConvertible();
        else otherwise(Value);
    }
}

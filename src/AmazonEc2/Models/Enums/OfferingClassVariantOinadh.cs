using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Describes whether the Reserved Instance is Standard or Convertible.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OfferingClassVariantOinadh>))]
public sealed class OfferingClassVariantOinadh : OpenStringEnum<OfferingClassVariantOinadh>
{
    private OfferingClassVariantOinadh(string value) : base(value)
    {
    }

    public static readonly OfferingClassVariantOinadh Standard = new("standard");

    public static readonly OfferingClassVariantOinadh Convertible = new("convertible");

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

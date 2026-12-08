using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The available payment option.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentOption>))]
public sealed class PaymentOption : OpenStringEnum<PaymentOption>
{
    private PaymentOption(string value) : base(value)
    {
    }

    public static readonly PaymentOption AllUpfront = new("AllUpfront");

    public static readonly PaymentOption PartialUpfront = new("PartialUpfront");

    public static readonly PaymentOption NoUpfront = new("NoUpfront");

    public TResult Match<TResult>(Func<TResult> onAllUpfront,
        Func<TResult> onPartialUpfront,
        Func<TResult> onNoUpfront,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllUpfront => onAllUpfront(),
            _ when this == PartialUpfront => onPartialUpfront(),
            _ when this == NoUpfront => onNoUpfront(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllUpfront, Action onPartialUpfront, Action onNoUpfront, Action<string> otherwise)
    {
        if (this == AllUpfront) onAllUpfront();
        else if (this == PartialUpfront) onPartialUpfront();
        else if (this == NoUpfront) onNoUpfront();
        else otherwise(Value);
    }
}

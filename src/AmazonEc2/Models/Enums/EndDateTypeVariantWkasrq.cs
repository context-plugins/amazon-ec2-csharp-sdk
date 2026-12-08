using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the way in which the Capacity Reservation ends. A Capacity Reservation can have one of the following end types: unlimited - The Capacity Reservation remains active until you explicitly cancel it. Do not provide an EndDate if the EndDateType is unlimited. limited - The Capacity Reservation expires automatically at a specified date and time. You must provide an EndDate value if the EndDateType value is limited.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndDateTypeVariantWkasrq>))]
public sealed class EndDateTypeVariantWkasrq : OpenStringEnum<EndDateTypeVariantWkasrq>
{
    private EndDateTypeVariantWkasrq(string value) : base(value)
    {
    }

    public static readonly EndDateTypeVariantWkasrq Unlimited = new("unlimited");

    public static readonly EndDateTypeVariantWkasrq Limited = new("limited");

    public TResult Match<TResult>(Func<TResult> onUnlimited,
        Func<TResult> onLimited,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unlimited => onUnlimited(),
            _ when this == Limited => onLimited(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnlimited, Action onLimited, Action<string> otherwise)
    {
        if (this == Unlimited) onUnlimited();
        else if (this == Limited) onLimited();
        else otherwise(Value);
    }
}

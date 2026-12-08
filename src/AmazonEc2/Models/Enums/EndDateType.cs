using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the way in which the Capacity Reservation ends. A Capacity Reservation can have one of the following end types: unlimited - The Capacity Reservation remains active until you explicitly cancel it. limited - The Capacity Reservation expires automatically at a specified date and time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndDateType>))]
public sealed class EndDateType : OpenStringEnum<EndDateType>
{
    private EndDateType(string value) : base(value)
    {
    }

    public static readonly EndDateType Unlimited = new("unlimited");

    public static readonly EndDateType Limited = new("limited");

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

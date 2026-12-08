using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The interruption type that determines how instances are terminated when capacity is reclaimed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterruptionTypeInterruptionInfo>))]
public sealed class InterruptionTypeInterruptionInfo : OpenStringEnum<InterruptionTypeInterruptionInfo>
{
    private InterruptionTypeInterruptionInfo(string value) : base(value)
    {
    }

    public static readonly InterruptionTypeInterruptionInfo Adhoc = new("adhoc");

    public TResult Match<TResult>(Func<TResult> onAdhoc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Adhoc => onAdhoc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdhoc, Action<string> otherwise)
    {
        if (this == Adhoc) onAdhoc();
        else otherwise(Value);
    }
}

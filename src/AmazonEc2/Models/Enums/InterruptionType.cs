using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of interruption policy applied to the interruptible reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterruptionType>))]
public sealed class InterruptionType : OpenStringEnum<InterruptionType>
{
    private InterruptionType(string value) : base(value)
    {
    }

    public static readonly InterruptionType Adhoc = new("adhoc");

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

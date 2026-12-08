using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The BGP status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BgpStatus>))]
public sealed class BgpStatus : OpenStringEnum<BgpStatus>
{
    private BgpStatus(string value) : base(value)
    {
    }

    public static readonly BgpStatus Up = new("up");

    public static readonly BgpStatus Down = new("down");

    public TResult Match<TResult>(Func<TResult> onUp, Func<TResult> onDown, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Up => onUp(),
            _ when this == Down => onDown(),
            _ => otherwise(Value)
        };

    public void Match(Action onUp, Action onDown, Action<string> otherwise)
    {
        if (this == Up) onUp();
        else if (this == Down) onDown();
        else otherwise(Value);
    }
}

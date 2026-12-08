using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the VPN tunnel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVgwTelemetry>))]
public sealed class StatusVgwTelemetry : OpenStringEnum<StatusVgwTelemetry>
{
    private StatusVgwTelemetry(string value) : base(value)
    {
    }

    public static readonly StatusVgwTelemetry Up = new("UP");

    public static readonly StatusVgwTelemetry Down = new("DOWN");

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

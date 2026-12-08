using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The operational status of the BFD session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRouteServerBfdStatus>))]
public sealed class StatusRouteServerBfdStatus : OpenStringEnum<StatusRouteServerBfdStatus>
{
    private StatusRouteServerBfdStatus(string value) : base(value)
    {
    }

    public static readonly StatusRouteServerBfdStatus Up = new("up");

    public static readonly StatusRouteServerBfdStatus Down = new("down");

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

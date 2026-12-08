using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of all instances listed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusWithoutInitializing>))]
public sealed class StatusWithoutInitializing : OpenStringEnum<StatusWithoutInitializing>
{
    private StatusWithoutInitializing(string value) : base(value)
    {
    }

    public static readonly StatusWithoutInitializing Ok = new("ok");

    public static readonly StatusWithoutInitializing Impaired = new("impaired");

    public TResult Match<TResult>(Func<TResult> onOk, Func<TResult> onImpaired, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Impaired => onImpaired(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onImpaired, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Impaired) onImpaired();
        else otherwise(Value);
    }
}

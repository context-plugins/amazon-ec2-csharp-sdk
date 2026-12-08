using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the high-bandwidth accelerator interconnect. Possible states include: ok the accelerator interconnect is healthy. impaired - accelerator interconnect communication is impaired. insufficient-data - insufficient data to determine accelerator interconnect status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterconnectStatus>))]
public sealed class InterconnectStatus : OpenStringEnum<InterconnectStatus>
{
    private InterconnectStatus(string value) : base(value)
    {
    }

    public static readonly InterconnectStatus Ok = new("ok");

    public static readonly InterconnectStatus Impaired = new("impaired");

    public static readonly InterconnectStatus InsufficientData = new("insufficient-data");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onImpaired,
        Func<TResult> onInsufficientData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Impaired => onImpaired(),
            _ when this == InsufficientData => onInsufficientData(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onImpaired, Action onInsufficientData, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Impaired) onImpaired();
        else if (this == InsufficientData) onInsufficientData();
        else otherwise(Value);
    }
}

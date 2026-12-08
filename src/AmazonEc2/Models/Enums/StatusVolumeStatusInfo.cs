using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the volume.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVolumeStatusInfo>))]
public sealed class StatusVolumeStatusInfo : OpenStringEnum<StatusVolumeStatusInfo>
{
    private StatusVolumeStatusInfo(string value) : base(value)
    {
    }

    public static readonly StatusVolumeStatusInfo Ok = new("ok");

    public static readonly StatusVolumeStatusInfo Impaired = new("impaired");

    public static readonly StatusVolumeStatusInfo InsufficientData = new("insufficient-data");

    public static readonly StatusVolumeStatusInfo Warning = new("warning");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onImpaired,
        Func<TResult> onInsufficientData,
        Func<TResult> onWarning,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Impaired => onImpaired(),
            _ when this == InsufficientData => onInsufficientData(),
            _ when this == Warning => onWarning(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk,
        Action onImpaired,
        Action onInsufficientData,
        Action onWarning,
        Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Impaired) onImpaired();
        else if (this == InsufficientData) onInsufficientData();
        else if (this == Warning) onWarning();
        else otherwise(Value);
    }
}

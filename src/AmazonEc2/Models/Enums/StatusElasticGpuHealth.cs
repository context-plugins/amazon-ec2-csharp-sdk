using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The health status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusElasticGpuHealth>))]
public sealed class StatusElasticGpuHealth : OpenStringEnum<StatusElasticGpuHealth>
{
    private StatusElasticGpuHealth(string value) : base(value)
    {
    }

    public static readonly StatusElasticGpuHealth Ok = new("OK");

    public static readonly StatusElasticGpuHealth Impaired = new("IMPAIRED");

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

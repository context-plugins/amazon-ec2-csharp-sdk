using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Spot Instance request type. For RunInstances, persistent Spot Instance requests are only supported when the instance interruption behavior is either hibernate or stop.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpotInstanceType>))]
public sealed class SpotInstanceType : OpenStringEnum<SpotInstanceType>
{
    private SpotInstanceType(string value) : base(value)
    {
    }

    public static readonly SpotInstanceType OneTime = new("one-time");

    public static readonly SpotInstanceType Persistent = new("persistent");

    public TResult Match<TResult>(Func<TResult> onOneTime,
        Func<TResult> onPersistent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneTime => onOneTime(),
            _ when this == Persistent => onPersistent(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneTime, Action onPersistent, Action<string> otherwise)
    {
        if (this == OneTime) onOneTime();
        else if (this == Persistent) onPersistent();
        else otherwise(Value);
    }
}

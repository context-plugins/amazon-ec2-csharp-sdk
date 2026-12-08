using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Determines how placement groups spread instances. Host – You can use host only with Outpost placement groups. Rack – No usage restrictions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpreadLevel>))]
public sealed class SpreadLevel : OpenStringEnum<SpreadLevel>
{
    private SpreadLevel(string value) : base(value)
    {
    }

    public static readonly SpreadLevel Host = new("host");

    public static readonly SpreadLevel Rack = new("rack");

    public TResult Match<TResult>(Func<TResult> onHost, Func<TResult> onRack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Host => onHost(),
            _ when this == Rack => onRack(),
            _ => otherwise(Value)
        };

    public void Match(Action onHost, Action onRack, Action<string> otherwise)
    {
        if (this == Host) onHost();
        else if (this == Rack) onRack();
        else otherwise(Value);
    }
}

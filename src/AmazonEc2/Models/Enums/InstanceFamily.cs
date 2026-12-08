using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The instance family.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceFamily>))]
public sealed class InstanceFamily : OpenStringEnum<InstanceFamily>
{
    private InstanceFamily(string value) : base(value)
    {
    }

    public static readonly InstanceFamily T2 = new("t2");

    public static readonly InstanceFamily T3 = new("t3");

    public static readonly InstanceFamily T3A = new("t3a");

    public static readonly InstanceFamily T4G = new("t4g");

    public static readonly InstanceFamily T8I = new("t8i");

    public TResult Match<TResult>(Func<TResult> onT2,
        Func<TResult> onT3,
        Func<TResult> onT3A,
        Func<TResult> onT4G,
        Func<TResult> onT8I,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == T2 => onT2(),
            _ when this == T3 => onT3(),
            _ when this == T3A => onT3A(),
            _ when this == T4G => onT4G(),
            _ when this == T8I => onT8I(),
            _ => otherwise(Value)
        };

    public void Match(Action onT2, Action onT3, Action onT3A, Action onT4G, Action onT8I, Action<string> otherwise)
    {
        if (this == T2) onT2();
        else if (this == T3) onT3();
        else if (this == T3A) onT3A();
        else if (this == T4G) onT4G();
        else if (this == T8I) onT8I();
        else otherwise(Value);
    }
}

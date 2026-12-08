using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether IPv6 support is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Ipv6Support>))]
public sealed class Ipv6Support : OpenStringEnum<Ipv6Support>
{
    private Ipv6Support(string value) : base(value)
    {
    }

    public static readonly Ipv6Support Enable = new("enable");

    public static readonly Ipv6Support Disable = new("disable");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}

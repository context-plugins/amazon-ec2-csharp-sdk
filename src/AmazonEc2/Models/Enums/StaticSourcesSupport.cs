using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specify whether to enable support for statically configuring multicast group sources for a domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StaticSourcesSupport>))]
public sealed class StaticSourcesSupport : OpenStringEnum<StaticSourcesSupport>
{
    private StaticSourcesSupport(string value) : base(value)
    {
    }

    public static readonly StaticSourcesSupport Enable = new("enable");

    public static readonly StaticSourcesSupport Disable = new("disable");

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

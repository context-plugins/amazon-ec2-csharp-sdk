using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specify whether to enable Internet Group Management Protocol (IGMP) version 2 for the transit gateway multicast domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Igmpv2Support>))]
public sealed class Igmpv2Support : OpenStringEnum<Igmpv2Support>
{
    private Igmpv2Support(string value) : base(value)
    {
    }

    public static readonly Igmpv2Support Enable = new("enable");

    public static readonly Igmpv2Support Disable = new("disable");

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

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether the transit gateway installs routes for the NAT CIDRs in the route tables to which the attachment propagates.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatSystemRouteSupport>))]
public sealed class NatSystemRouteSupport : OpenStringEnum<NatSystemRouteSupport>
{
    private NatSystemRouteSupport(string value) : base(value)
    {
    }

    public static readonly NatSystemRouteSupport Enable = new("enable");

    public static readonly NatSystemRouteSupport Disable = new("disable");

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

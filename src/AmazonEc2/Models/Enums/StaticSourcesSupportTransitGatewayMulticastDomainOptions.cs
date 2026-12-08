using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether support for statically configuring transit gateway multicast group sources is turned on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StaticSourcesSupportTransitGatewayMulticastDomainOptions>))]
public sealed class StaticSourcesSupportTransitGatewayMulticastDomainOptions : OpenStringEnum<StaticSourcesSupportTransitGatewayMulticastDomainOptions>
{
    private StaticSourcesSupportTransitGatewayMulticastDomainOptions(string value) : base(value)
    {
    }

    public static readonly StaticSourcesSupportTransitGatewayMulticastDomainOptions Enable = new("enable");

    public static readonly StaticSourcesSupportTransitGatewayMulticastDomainOptions Disable = new("disable");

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

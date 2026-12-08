using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether Internet Group Management Protocol (IGMP) version 2 is turned on for the transit gateway multicast domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Igmpv2SupportTransitGatewayMulticastDomainOptions>))]
public sealed class Igmpv2SupportTransitGatewayMulticastDomainOptions : OpenStringEnum<Igmpv2SupportTransitGatewayMulticastDomainOptions>
{
    private Igmpv2SupportTransitGatewayMulticastDomainOptions(string value) : base(value)
    {
    }

    public static readonly Igmpv2SupportTransitGatewayMulticastDomainOptions Enable = new("enable");

    public static readonly Igmpv2SupportTransitGatewayMulticastDomainOptions Disable = new("disable");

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

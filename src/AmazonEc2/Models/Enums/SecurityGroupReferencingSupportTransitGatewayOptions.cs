using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables you to reference a security group across VPCs attached to a transit gateway to simplify security group management. This option is disabled by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecurityGroupReferencingSupportTransitGatewayOptions>))]
public sealed class SecurityGroupReferencingSupportTransitGatewayOptions : OpenStringEnum<SecurityGroupReferencingSupportTransitGatewayOptions>
{
    private SecurityGroupReferencingSupportTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly SecurityGroupReferencingSupportTransitGatewayOptions Enable = new("enable");

    public static readonly SecurityGroupReferencingSupportTransitGatewayOptions Disable = new("disable");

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

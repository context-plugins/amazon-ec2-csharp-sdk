using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to exclude VPC peering connection traffic from encryption enforcement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpcPeeringExclusion>))]
public sealed class VpcPeeringExclusion : OpenStringEnum<VpcPeeringExclusion>
{
    private VpcPeeringExclusion(string value) : base(value)
    {
    }

    public static readonly VpcPeeringExclusion Enable = new("enable");

    public static readonly VpcPeeringExclusion Disable = new("disable");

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

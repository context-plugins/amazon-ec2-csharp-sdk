using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to exclude VPC peering connection resource from account-level encryption enforcement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpcPeeringEnable>))]
public sealed class VpcPeeringEnable : OpenStringEnum<VpcPeeringEnable>
{
    private VpcPeeringEnable(string value) : base(value)
    {
    }

    public static readonly VpcPeeringEnable Enable = new("enable");

    public static readonly VpcPeeringEnable Disable = new("disable");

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

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to exclude VPC Lattice service from account-level encryption enforcement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpcLatticeEnable>))]
public sealed class VpcLatticeEnable : OpenStringEnum<VpcLatticeEnable>
{
    private VpcLatticeEnable(string value) : base(value)
    {
    }

    public static readonly VpcLatticeEnable Enable = new("enable");

    public static readonly VpcLatticeEnable Disable = new("disable");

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

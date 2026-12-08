using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to exclude VPC Lattice traffic from encryption enforcement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpcLatticeExclusion>))]
public sealed class VpcLatticeExclusion : OpenStringEnum<VpcLatticeExclusion>
{
    private VpcLatticeExclusion(string value) : base(value)
    {
    }

    public static readonly VpcLatticeExclusion Enable = new("enable");

    public static readonly VpcLatticeExclusion Disable = new("disable");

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

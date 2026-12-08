using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enable or disable automatic association with the default association route table. Enabled by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultRouteTableAssociation>))]
public sealed class DefaultRouteTableAssociation : OpenStringEnum<DefaultRouteTableAssociation>
{
    private DefaultRouteTableAssociation(string value) : base(value)
    {
    }

    public static readonly DefaultRouteTableAssociation Enable = new("enable");

    public static readonly DefaultRouteTableAssociation Disable = new("disable");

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

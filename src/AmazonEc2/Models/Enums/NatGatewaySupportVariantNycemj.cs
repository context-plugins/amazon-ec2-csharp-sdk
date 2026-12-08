using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of NAT gateway support for the attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupportVariantNycemj>))]
public sealed class NatGatewaySupportVariantNycemj : OpenStringEnum<NatGatewaySupportVariantNycemj>
{
    private NatGatewaySupportVariantNycemj(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupportVariantNycemj Enabled = new("enabled");

    public static readonly NatGatewaySupportVariantNycemj Disabled = new("disabled");

    public static readonly NatGatewaySupportVariantNycemj Enabling = new("enabling");

    public static readonly NatGatewaySupportVariantNycemj Disabling = new("disabling");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onEnabling,
        Func<TResult> onDisabling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Enabling => onEnabling(),
            _ when this == Disabling => onDisabling(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onDisabled,
        Action onEnabling,
        Action onDisabling,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Enabling) onEnabling();
        else if (this == Disabling) onDisabling();
        else otherwise(Value);
    }
}

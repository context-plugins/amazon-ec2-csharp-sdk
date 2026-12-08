using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether the transit gateway installs routes for the NAT CIDRs in the route tables to which the attachment propagates. For VPC attachments, the transit gateway always installs these routes. You can enable or disable this option only for Amazon Web Services Direct Connect gateway attachments and Site-to-Site VPN attachments that use dynamic routing. For these attachments, the default is enable. If you omit this parameter, the current value doesn't change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatSystemRouteSupportVariantBvlxgm>))]
public sealed class NatSystemRouteSupportVariantBvlxgm : OpenStringEnum<NatSystemRouteSupportVariantBvlxgm>
{
    private NatSystemRouteSupportVariantBvlxgm(string value) : base(value)
    {
    }

    public static readonly NatSystemRouteSupportVariantBvlxgm Enable = new("enable");

    public static readonly NatSystemRouteSupportVariantBvlxgm Disable = new("disable");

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

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies the overall SIP status for the instance. To enable all SIP settings, specify enabled. To disable all SIP settings, specify disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MacSystemIntegrityProtectionStatus>))]
public sealed class MacSystemIntegrityProtectionStatus : OpenStringEnum<MacSystemIntegrityProtectionStatus>
{
    private MacSystemIntegrityProtectionStatus(string value) : base(value)
    {
    }

    public static readonly MacSystemIntegrityProtectionStatus Enabled = new("enabled");

    public static readonly MacSystemIntegrityProtectionStatus Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}

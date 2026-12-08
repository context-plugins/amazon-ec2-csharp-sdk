using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables Apple Internal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AppleInternalMacSystemIntegrityProtectionConfigurationRequest>))]
public sealed class AppleInternalMacSystemIntegrityProtectionConfigurationRequest : OpenStringEnum<AppleInternalMacSystemIntegrityProtectionConfigurationRequest>
{
    private AppleInternalMacSystemIntegrityProtectionConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly AppleInternalMacSystemIntegrityProtectionConfigurationRequest Enabled = new("enabled");

    public static readonly AppleInternalMacSystemIntegrityProtectionConfigurationRequest Disabled = new("disabled");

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

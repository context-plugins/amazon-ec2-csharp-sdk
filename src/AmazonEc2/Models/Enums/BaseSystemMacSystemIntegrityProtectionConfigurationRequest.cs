using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables Base System.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BaseSystemMacSystemIntegrityProtectionConfigurationRequest>))]
public sealed class BaseSystemMacSystemIntegrityProtectionConfigurationRequest : OpenStringEnum<BaseSystemMacSystemIntegrityProtectionConfigurationRequest>
{
    private BaseSystemMacSystemIntegrityProtectionConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly BaseSystemMacSystemIntegrityProtectionConfigurationRequest Enabled = new("enabled");

    public static readonly BaseSystemMacSystemIntegrityProtectionConfigurationRequest Disabled = new("disabled");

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

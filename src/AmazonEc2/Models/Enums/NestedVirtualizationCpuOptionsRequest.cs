using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to enable the instance for nested virtualization. Nested virtualization is supported only on 8th generation Intel-based instance types (c8i, m8i, r8i, and their flex variants). When nested virtualization is enabled, Virtual Secure Mode (VSM) is automatically disabled for the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NestedVirtualizationCpuOptionsRequest>))]
public sealed class NestedVirtualizationCpuOptionsRequest : OpenStringEnum<NestedVirtualizationCpuOptionsRequest>
{
    private NestedVirtualizationCpuOptionsRequest(string value) : base(value)
    {
    }

    public static readonly NestedVirtualizationCpuOptionsRequest Enabled = new("enabled");

    public static readonly NestedVirtualizationCpuOptionsRequest Disabled = new("disabled");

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

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to enable or disable nested virtualization for the instance. When nested virtualization is enabled, Virtual Secure Mode (VSM) is automatically disabled for the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NestedVirtualizationVariantWunngx>))]
public sealed class NestedVirtualizationVariantWunngx : OpenStringEnum<NestedVirtualizationVariantWunngx>
{
    private NestedVirtualizationVariantWunngx(string value) : base(value)
    {
    }

    public static readonly NestedVirtualizationVariantWunngx Enabled = new("enabled");

    public static readonly NestedVirtualizationVariantWunngx Disabled = new("disabled");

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

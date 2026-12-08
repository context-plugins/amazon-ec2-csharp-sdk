using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the instance is enabled for nested virtualization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NestedVirtualization>))]
public sealed class NestedVirtualization : OpenStringEnum<NestedVirtualization>
{
    private NestedVirtualization(string value) : base(value)
    {
    }

    public static readonly NestedVirtualization Enabled = new("enabled");

    public static readonly NestedVirtualization Disabled = new("disabled");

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

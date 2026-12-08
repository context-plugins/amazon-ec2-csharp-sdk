using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether nested virtualization has been enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NestedVirtualizationModifyInstanceCpuOptionsResult>))]
public sealed class NestedVirtualizationModifyInstanceCpuOptionsResult : OpenStringEnum<NestedVirtualizationModifyInstanceCpuOptionsResult>
{
    private NestedVirtualizationModifyInstanceCpuOptionsResult(string value) : base(value)
    {
    }

    public static readonly NestedVirtualizationModifyInstanceCpuOptionsResult Enabled = new("enabled");

    public static readonly NestedVirtualizationModifyInstanceCpuOptionsResult Disabled = new("disabled");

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

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether Debugging Restrictions was enabled or disabled by the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DebuggingRestrictions>))]
public sealed class DebuggingRestrictions : OpenStringEnum<DebuggingRestrictions>
{
    private DebuggingRestrictions(string value) : base(value)
    {
    }

    public static readonly DebuggingRestrictions Enabled = new("enabled");

    public static readonly DebuggingRestrictions Disabled = new("disabled");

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

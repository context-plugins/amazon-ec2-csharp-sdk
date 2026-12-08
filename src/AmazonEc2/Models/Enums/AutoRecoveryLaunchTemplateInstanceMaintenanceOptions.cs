using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Disables the automatic recovery behavior of your instance or sets it to default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoRecoveryLaunchTemplateInstanceMaintenanceOptions>))]
public sealed class AutoRecoveryLaunchTemplateInstanceMaintenanceOptions : OpenStringEnum<AutoRecoveryLaunchTemplateInstanceMaintenanceOptions>
{
    private AutoRecoveryLaunchTemplateInstanceMaintenanceOptions(string value) : base(value)
    {
    }

    public static readonly AutoRecoveryLaunchTemplateInstanceMaintenanceOptions Default = new("default");

    public static readonly AutoRecoveryLaunchTemplateInstanceMaintenanceOptions Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onDisabled, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}

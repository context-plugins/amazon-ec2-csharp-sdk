using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Provides information on the current automatic recovery behavior of your instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoRecoveryModifyInstanceMaintenanceOptionsResult>))]
public sealed class AutoRecoveryModifyInstanceMaintenanceOptionsResult : OpenStringEnum<AutoRecoveryModifyInstanceMaintenanceOptionsResult>
{
    private AutoRecoveryModifyInstanceMaintenanceOptionsResult(string value) : base(value)
    {
    }

    public static readonly AutoRecoveryModifyInstanceMaintenanceOptionsResult Disabled = new("disabled");

    public static readonly AutoRecoveryModifyInstanceMaintenanceOptionsResult Default = new("default");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onDefault, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}

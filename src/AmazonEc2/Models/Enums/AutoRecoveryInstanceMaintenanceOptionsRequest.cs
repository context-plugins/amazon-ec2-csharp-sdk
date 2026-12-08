using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Disables the automatic recovery behavior of your instance or sets it to default. For more information, see Simplified automatic recovery.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoRecoveryInstanceMaintenanceOptionsRequest>))]
public sealed class AutoRecoveryInstanceMaintenanceOptionsRequest : OpenStringEnum<AutoRecoveryInstanceMaintenanceOptionsRequest>
{
    private AutoRecoveryInstanceMaintenanceOptionsRequest(string value) : base(value)
    {
    }

    public static readonly AutoRecoveryInstanceMaintenanceOptionsRequest Disabled = new("disabled");

    public static readonly AutoRecoveryInstanceMaintenanceOptionsRequest Default = new("default");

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

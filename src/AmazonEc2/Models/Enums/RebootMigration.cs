using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to attempt reboot migration during a user-initiated reboot of an instance that has a scheduled system-reboot event: default - Amazon EC2 attempts to migrate the instance to new hardware (reboot migration). If successful, the system-reboot event is cleared. If unsuccessful, an in-place reboot occurs and the event remains scheduled. disabled - Amazon EC2 keeps the instance on the same hardware (in-place reboot). The system-reboot event remains scheduled. This setting only applies to supported instances that have a scheduled reboot event. For more information, see Enable or disa
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RebootMigration>))]
public sealed class RebootMigration : OpenStringEnum<RebootMigration>
{
    private RebootMigration(string value) : base(value)
    {
    }

    public static readonly RebootMigration Disabled = new("disabled");

    public static readonly RebootMigration Default = new("default");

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

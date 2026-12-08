using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether reboot migration during a user-initiated reboot is supported for instances that have a scheduled system-reboot event. For more information, see Enable or disable reboot migration in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RebootMigrationSupport>))]
public sealed class RebootMigrationSupport : OpenStringEnum<RebootMigrationSupport>
{
    private RebootMigrationSupport(string value) : base(value)
    {
    }

    public static readonly RebootMigrationSupport Unsupported = new("unsupported");

    public static readonly RebootMigrationSupport Supported = new("supported");

    public TResult Match<TResult>(Func<TResult> onUnsupported,
        Func<TResult> onSupported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unsupported => onUnsupported(),
            _ when this == Supported => onSupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnsupported, Action onSupported, Action<string> otherwise)
    {
        if (this == Unsupported) onUnsupported();
        else if (this == Supported) onSupported();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specify enabled to apply the image criteria specified by the Allowed AMIs settings. Specify audit-mode so that you can check which AMIs will be allowed or not allowed by the image criteria.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllowedImagesSettingsStateEnabled>))]
public sealed class AllowedImagesSettingsStateEnabled : OpenStringEnum<AllowedImagesSettingsStateEnabled>
{
    private AllowedImagesSettingsStateEnabled(string value) : base(value)
    {
    }

    public static readonly AllowedImagesSettingsStateEnabled Enabled = new("enabled");

    public static readonly AllowedImagesSettingsStateEnabled AuditMode = new("audit-mode");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onAuditMode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == AuditMode => onAuditMode(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onAuditMode, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == AuditMode) onAuditMode();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Returns enabled or audit-mode if the request succeeds; otherwise, it returns an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllowedImagesSettingsStateEnableAllowedImagesSettingsResult>))]
public sealed class AllowedImagesSettingsStateEnableAllowedImagesSettingsResult : OpenStringEnum<AllowedImagesSettingsStateEnableAllowedImagesSettingsResult>
{
    private AllowedImagesSettingsStateEnableAllowedImagesSettingsResult(string value) : base(value)
    {
    }

    public static readonly AllowedImagesSettingsStateEnableAllowedImagesSettingsResult Enabled = new("enabled");

    public static readonly AllowedImagesSettingsStateEnableAllowedImagesSettingsResult AuditMode = new("audit-mode");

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

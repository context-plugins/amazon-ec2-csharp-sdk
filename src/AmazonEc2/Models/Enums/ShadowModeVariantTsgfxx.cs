using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether the authorization policy is evaluated in shadow mode. Possible values include: enabled - The authorization policy is evaluated and the results are logged, but access is not enforced. disabled - The authorization policy is enforced. The default value is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShadowModeVariantTsgfxx>))]
public sealed class ShadowModeVariantTsgfxx : OpenStringEnum<ShadowModeVariantTsgfxx>
{
    private ShadowModeVariantTsgfxx(string value) : base(value)
    {
    }

    public static readonly ShadowModeVariantTsgfxx Enabled = new("enabled");

    public static readonly ShadowModeVariantTsgfxx Disabled = new("disabled");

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

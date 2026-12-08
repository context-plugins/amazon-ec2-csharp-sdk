using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to enforce the requirement of IMDSv2 on an instance at the time of launch. When enforcement is enabled, the instance can't launch unless IMDSv2 (HttpTokens) is set to required. For more information, see Enforce IMDSv2 at the account level in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpTokensEnforcedNopreference>))]
public sealed class HttpTokensEnforcedNopreference : OpenStringEnum<HttpTokensEnforcedNopreference>
{
    private HttpTokensEnforcedNopreference(string value) : base(value)
    {
    }

    public static readonly HttpTokensEnforcedNopreference Disabled = new("disabled");

    public static readonly HttpTokensEnforcedNopreference Enabled = new("enabled");

    public static readonly HttpTokensEnforcedNopreference NoPreference = new("no-preference");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onEnabled,
        Func<TResult> onNoPreference,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ when this == NoPreference => onNoPreference(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action onNoPreference, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else if (this == NoPreference) onNoPreference();
        else otherwise(Value);
    }
}

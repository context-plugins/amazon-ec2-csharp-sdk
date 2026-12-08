using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to enforce the requirement of IMDSv2 on an instance at the time of launch. When enforcement is enabled, the instance can't launch unless IMDSv2 (HttpTokens) is set to required.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpTokensEnforced>))]
public sealed class HttpTokensEnforced : OpenStringEnum<HttpTokensEnforced>
{
    private HttpTokensEnforced(string value) : base(value)
    {
    }

    public static readonly HttpTokensEnforced Disabled = new("disabled");

    public static readonly HttpTokensEnforced Enabled = new("enabled");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables the IMDS endpoint on an instance. When disabled, the instance metadata can't be accessed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpEndpointNopreference>))]
public sealed class HttpEndpointNopreference : OpenStringEnum<HttpEndpointNopreference>
{
    private HttpEndpointNopreference(string value) : base(value)
    {
    }

    public static readonly HttpEndpointNopreference Disabled = new("disabled");

    public static readonly HttpEndpointNopreference Enabled = new("enabled");

    public static readonly HttpEndpointNopreference NoPreference = new("no-preference");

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

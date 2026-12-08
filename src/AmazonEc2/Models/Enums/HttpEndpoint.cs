using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables the HTTP metadata endpoint on your instances. enabled - The HTTP metadata endpoint is enabled. disabled - The HTTP metadata endpoint is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpEndpoint>))]
public sealed class HttpEndpoint : OpenStringEnum<HttpEndpoint>
{
    private HttpEndpoint(string value) : base(value)
    {
    }

    public static readonly HttpEndpoint Disabled = new("disabled");

    public static readonly HttpEndpoint Enabled = new("enabled");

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

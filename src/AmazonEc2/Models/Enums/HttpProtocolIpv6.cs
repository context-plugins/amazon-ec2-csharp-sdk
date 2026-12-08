using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the IPv6 endpoint for the instance metadata service is enabled or disabled. Default: disabled
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpProtocolIpv6>))]
public sealed class HttpProtocolIpv6 : OpenStringEnum<HttpProtocolIpv6>
{
    private HttpProtocolIpv6(string value) : base(value)
    {
    }

    public static readonly HttpProtocolIpv6 Disabled = new("disabled");

    public static readonly HttpProtocolIpv6 Enabled = new("enabled");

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

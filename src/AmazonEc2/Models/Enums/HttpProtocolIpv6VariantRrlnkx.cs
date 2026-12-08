using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables the IPv6 endpoint for the instance metadata service. Applies only if you enabled the HTTP metadata endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpProtocolIpv6VariantRrlnkx>))]
public sealed class HttpProtocolIpv6VariantRrlnkx : OpenStringEnum<HttpProtocolIpv6VariantRrlnkx>
{
    private HttpProtocolIpv6VariantRrlnkx(string value) : base(value)
    {
    }

    public static readonly HttpProtocolIpv6VariantRrlnkx Disabled = new("disabled");

    public static readonly HttpProtocolIpv6VariantRrlnkx Enabled = new("enabled");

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

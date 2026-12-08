using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables the IPv6 endpoint for the instance metadata service. Default: disabled
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpProtocolIpv6InstanceMetadataOptionsRequest>))]
public sealed class HttpProtocolIpv6InstanceMetadataOptionsRequest : OpenStringEnum<HttpProtocolIpv6InstanceMetadataOptionsRequest>
{
    private HttpProtocolIpv6InstanceMetadataOptionsRequest(string value) : base(value)
    {
    }

    public static readonly HttpProtocolIpv6InstanceMetadataOptionsRequest Disabled = new("disabled");

    public static readonly HttpProtocolIpv6InstanceMetadataOptionsRequest Enabled = new("enabled");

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

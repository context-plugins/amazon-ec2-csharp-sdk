using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The VPC attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeEnableDnsSupport>))]
public sealed class AttributeEnableDnsSupport : OpenStringEnum<AttributeEnableDnsSupport>
{
    private AttributeEnableDnsSupport(string value) : base(value)
    {
    }

    public static readonly AttributeEnableDnsSupport EnableDnsSupport = new("enableDnsSupport");

    public static readonly AttributeEnableDnsSupport EnableDnsHostnames = new("enableDnsHostnames");

    public static readonly AttributeEnableDnsSupport EnableNetworkAddressUsageMetrics = new(
        "enableNetworkAddressUsageMetrics");

    public TResult Match<TResult>(Func<TResult> onEnableDnsSupport,
        Func<TResult> onEnableDnsHostnames,
        Func<TResult> onEnableNetworkAddressUsageMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EnableDnsSupport => onEnableDnsSupport(),
            _ when this == EnableDnsHostnames => onEnableDnsHostnames(),
            _ when this == EnableNetworkAddressUsageMetrics => onEnableNetworkAddressUsageMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnableDnsSupport,
        Action onEnableDnsHostnames,
        Action onEnableNetworkAddressUsageMetrics,
        Action<string> otherwise)
    {
        if (this == EnableDnsSupport) onEnableDnsSupport();
        else if (this == EnableDnsHostnames) onEnableDnsHostnames();
        else if (this == EnableNetworkAddressUsageMetrics) onEnableNetworkAddressUsageMetrics();
        else otherwise(Value);
    }
}

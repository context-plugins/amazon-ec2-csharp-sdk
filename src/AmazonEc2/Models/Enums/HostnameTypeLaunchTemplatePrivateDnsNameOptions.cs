using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of hostname to assign to an instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostnameTypeLaunchTemplatePrivateDnsNameOptions>))]
public sealed class HostnameTypeLaunchTemplatePrivateDnsNameOptions : OpenStringEnum<HostnameTypeLaunchTemplatePrivateDnsNameOptions>
{
    private HostnameTypeLaunchTemplatePrivateDnsNameOptions(string value) : base(value)
    {
    }

    public static readonly HostnameTypeLaunchTemplatePrivateDnsNameOptions IpName = new("ip-name");

    public static readonly HostnameTypeLaunchTemplatePrivateDnsNameOptions ResourceName = new("resource-name");

    public TResult Match<TResult>(Func<TResult> onIpName,
        Func<TResult> onResourceName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IpName => onIpName(),
            _ when this == ResourceName => onResourceName(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpName, Action onResourceName, Action<string> otherwise)
    {
        if (this == IpName) onIpName();
        else if (this == ResourceName) onResourceName();
        else otherwise(Value);
    }
}

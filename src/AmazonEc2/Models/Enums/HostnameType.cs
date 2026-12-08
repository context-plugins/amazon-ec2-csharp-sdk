using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of hostname to assign to an instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostnameType>))]
public sealed class HostnameType : OpenStringEnum<HostnameType>
{
    private HostnameType(string value) : base(value)
    {
    }

    public static readonly HostnameType IpName = new("ip-name");

    public static readonly HostnameType ResourceName = new("resource-name");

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

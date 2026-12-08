using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP address type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AddressType>))]
public sealed class AddressType : OpenStringEnum<AddressType>
{
    private AddressType(string value) : base(value)
    {
    }

    public static readonly AddressType ServiceManagedIp = new("service-managed-ip");

    public static readonly AddressType ServiceManagedByoip = new("service-managed-byoip");

    public static readonly AddressType AmazonOwnedEip = new("amazon-owned-eip");

    public static readonly AddressType AmazonOwnedContig = new("amazon-owned-contig");

    public static readonly AddressType Byoip = new("byoip");

    public static readonly AddressType Ec2PublicIp = new("ec2-public-ip");

    public static readonly AddressType AnycastIpListIp = new("anycast-ip-list-ip");

    public TResult Match<TResult>(Func<TResult> onServiceManagedIp,
        Func<TResult> onServiceManagedByoip,
        Func<TResult> onAmazonOwnedEip,
        Func<TResult> onAmazonOwnedContig,
        Func<TResult> onByoip,
        Func<TResult> onEc2PublicIp,
        Func<TResult> onAnycastIpListIp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceManagedIp => onServiceManagedIp(),
            _ when this == ServiceManagedByoip => onServiceManagedByoip(),
            _ when this == AmazonOwnedEip => onAmazonOwnedEip(),
            _ when this == AmazonOwnedContig => onAmazonOwnedContig(),
            _ when this == Byoip => onByoip(),
            _ when this == Ec2PublicIp => onEc2PublicIp(),
            _ when this == AnycastIpListIp => onAnycastIpListIp(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceManagedIp,
        Action onServiceManagedByoip,
        Action onAmazonOwnedEip,
        Action onAmazonOwnedContig,
        Action onByoip,
        Action onEc2PublicIp,
        Action onAnycastIpListIp,
        Action<string> otherwise)
    {
        if (this == ServiceManagedIp) onServiceManagedIp();
        else if (this == ServiceManagedByoip) onServiceManagedByoip();
        else if (this == AmazonOwnedEip) onAmazonOwnedEip();
        else if (this == AmazonOwnedContig) onAmazonOwnedContig();
        else if (this == Byoip) onByoip();
        else if (this == Ec2PublicIp) onEc2PublicIp();
        else if (this == AnycastIpListIp) onAnycastIpListIp();
        else otherwise(Value);
    }
}

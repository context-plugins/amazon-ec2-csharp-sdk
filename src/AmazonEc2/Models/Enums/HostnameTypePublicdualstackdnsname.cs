using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The public hostname type. For more information, see EC2 instance hostnames, DNS names, and domains in the Amazon EC2 User Guide. public-dual-stack-dns-name: A dual-stack public hostname for a network interface. Requests from within the VPC resolve to both the private IPv4 address and the IPv6 Global Unicast Address of the network interface. Requests from the internet resolve to both the public IPv4 and the IPv6 GUA address of the network interface. public-ipv4-dns-name: An IPv4-enabled public hostname for a network interface. Requests from within the VPC resolve to the private primary IPv4 add
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostnameTypePublicdualstackdnsname>))]
public sealed class HostnameTypePublicdualstackdnsname : OpenStringEnum<HostnameTypePublicdualstackdnsname>
{
    private HostnameTypePublicdualstackdnsname(string value) : base(value)
    {
    }

    public static readonly HostnameTypePublicdualstackdnsname PublicDualStackDnsName = new(
        "public-dual-stack-dns-name");

    public static readonly HostnameTypePublicdualstackdnsname PublicIpv4DnsName = new("public-ipv4-dns-name");

    public static readonly HostnameTypePublicdualstackdnsname PublicIpv6DnsName = new("public-ipv6-dns-name");

    public TResult Match<TResult>(Func<TResult> onPublicDualStackDnsName,
        Func<TResult> onPublicIpv4DnsName,
        Func<TResult> onPublicIpv6DnsName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PublicDualStackDnsName => onPublicDualStackDnsName(),
            _ when this == PublicIpv4DnsName => onPublicIpv4DnsName(),
            _ when this == PublicIpv6DnsName => onPublicIpv6DnsName(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublicDualStackDnsName,
        Action onPublicIpv4DnsName,
        Action onPublicIpv6DnsName,
        Action<string> otherwise)
    {
        if (this == PublicDualStackDnsName) onPublicDualStackDnsName();
        else if (this == PublicIpv4DnsName) onPublicIpv4DnsName();
        else if (this == PublicIpv6DnsName) onPublicIpv6DnsName();
        else otherwise(Value);
    }
}

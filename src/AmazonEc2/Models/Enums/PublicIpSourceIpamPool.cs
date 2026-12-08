using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP address source for pools in the public scope. Only used for provisioning IP address CIDRs to pools in the public scope. Default is BYOIP. For more information, see Create IPv6 pools in the Amazon VPC IPAM User Guide. By default, you can add only one Amazon-provided IPv6 CIDR block to a top-level IPv6 pool. For information on increasing the default limit, see Quotas for your IPAM in the Amazon VPC IPAM User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublicIpSourceIpamPool>))]
public sealed class PublicIpSourceIpamPool : OpenStringEnum<PublicIpSourceIpamPool>
{
    private PublicIpSourceIpamPool(string value) : base(value)
    {
    }

    public static readonly PublicIpSourceIpamPool Amazon = new("amazon");

    public static readonly PublicIpSourceIpamPool Byoip = new("byoip");

    public TResult Match<TResult>(Func<TResult> onAmazon, Func<TResult> onByoip, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Amazon => onAmazon(),
            _ when this == Byoip => onByoip(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazon, Action onByoip, Action<string> otherwise)
    {
        if (this == Amazon) onAmazon();
        else if (this == Byoip) onByoip();
        else otherwise(Value);
    }
}

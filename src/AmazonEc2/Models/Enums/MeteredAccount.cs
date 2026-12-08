using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// A metered account is an Amazon Web Services account that is charged for active IP addresses managed in IPAM. For more information, see Enable cost distribution in the Amazon VPC IPAM User Guide. Possible values: ipam-owner (default): The Amazon Web Services account which owns the IPAM is charged for all active IP addresses managed in IPAM. resource-owner: The Amazon Web Services account that owns the IP address is charged for the active IP address.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MeteredAccount>))]
public sealed class MeteredAccount : OpenStringEnum<MeteredAccount>
{
    private MeteredAccount(string value) : base(value)
    {
    }

    public static readonly MeteredAccount IpamOwner = new("ipam-owner");

    public static readonly MeteredAccount ResourceOwner = new("resource-owner");

    public TResult Match<TResult>(Func<TResult> onIpamOwner,
        Func<TResult> onResourceOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IpamOwner => onIpamOwner(),
            _ when this == ResourceOwner => onResourceOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpamOwner, Action onResourceOwner, Action<string> otherwise)
    {
        if (this == IpamOwner) onIpamOwner();
        else if (this == ResourceOwner) onResourceOwner();
        else otherwise(Value);
    }
}

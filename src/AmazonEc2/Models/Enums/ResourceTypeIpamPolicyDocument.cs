using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The resource type of the IPAM policy document. The Amazon Web Services service or resource type that can use IP addresses through IPAM policies. Supported services and resource types include: Elastic IP addresses
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeIpamPolicyDocument>))]
public sealed class ResourceTypeIpamPolicyDocument : OpenStringEnum<ResourceTypeIpamPolicyDocument>
{
    private ResourceTypeIpamPolicyDocument(string value) : base(value)
    {
    }

    public static readonly ResourceTypeIpamPolicyDocument Alb = new("alb");

    public static readonly ResourceTypeIpamPolicyDocument Eip = new("eip");

    public static readonly ResourceTypeIpamPolicyDocument Rds = new("rds");

    public static readonly ResourceTypeIpamPolicyDocument Rnat = new("rnat");

    public TResult Match<TResult>(Func<TResult> onAlb,
        Func<TResult> onEip,
        Func<TResult> onRds,
        Func<TResult> onRnat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Alb => onAlb(),
            _ when this == Eip => onEip(),
            _ when this == Rds => onRds(),
            _ when this == Rnat => onRnat(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlb, Action onEip, Action onRds, Action onRnat, Action<string> otherwise)
    {
        if (this == Alb) onAlb();
        else if (this == Eip) onEip();
        else if (this == Rds) onRds();
        else if (this == Rnat) onRnat();
        else otherwise(Value);
    }
}

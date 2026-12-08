using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The resource type for which to modify the allocation rules. The Amazon Web Services service or resource type that can use IP addresses through IPAM policies. Supported services and resource types include: Elastic IP addresses
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeRds>))]
public sealed class ResourceTypeRds : OpenStringEnum<ResourceTypeRds>
{
    private ResourceTypeRds(string value) : base(value)
    {
    }

    public static readonly ResourceTypeRds Alb = new("alb");

    public static readonly ResourceTypeRds Eip = new("eip");

    public static readonly ResourceTypeRds Rds = new("rds");

    public static readonly ResourceTypeRds Rnat = new("rnat");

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

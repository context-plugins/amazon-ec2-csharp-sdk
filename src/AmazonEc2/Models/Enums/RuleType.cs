using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of CIDR selection rule. Valid values include include for selecting CIDRs that match the conditions, and exclude for excluding CIDRs that match the conditions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleType>))]
public sealed class RuleType : OpenStringEnum<RuleType>
{
    private RuleType(string value) : base(value)
    {
    }

    public static readonly RuleType StaticCidr = new("static-cidr");

    public static readonly RuleType IpamResourceCidr = new("ipam-resource-cidr");

    public static readonly RuleType IpamPoolCidr = new("ipam-pool-cidr");

    public TResult Match<TResult>(Func<TResult> onStaticCidr,
        Func<TResult> onIpamResourceCidr,
        Func<TResult> onIpamPoolCidr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StaticCidr => onStaticCidr(),
            _ when this == IpamResourceCidr => onIpamResourceCidr(),
            _ when this == IpamPoolCidr => onIpamPoolCidr(),
            _ => otherwise(Value)
        };

    public void Match(Action onStaticCidr, Action onIpamResourceCidr, Action onIpamPoolCidr, Action<string> otherwise)
    {
        if (this == StaticCidr) onStaticCidr();
        else if (this == IpamResourceCidr) onIpamResourceCidr();
        else if (this == IpamPoolCidr) onIpamPoolCidr();
        else otherwise(Value);
    }
}

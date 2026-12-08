using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of network interface. The default is interface. If you specify efa-only, do not assign any IP addresses to the network interface. EFA-only network interfaces do not support IP addresses. The only supported values are interface, efa, efa-only, and trunk.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi>))]
public sealed class InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi : OpenStringEnum<InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi>
{
    private InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi(string value) : base(value)
    {
    }

    public static readonly InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi Efa = new("efa");

    public static readonly InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi EfaOnly = new("efa-only");

    public static readonly InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi Branch = new("branch");

    public static readonly InterfaceTypeAmazonElasticComputeCloudNetworkInterfaceApi Trunk = new("trunk");

    public TResult Match<TResult>(Func<TResult> onEfa,
        Func<TResult> onEfaOnly,
        Func<TResult> onBranch,
        Func<TResult> onTrunk,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Efa => onEfa(),
            _ when this == EfaOnly => onEfaOnly(),
            _ when this == Branch => onBranch(),
            _ when this == Trunk => onTrunk(),
            _ => otherwise(Value)
        };

    public void Match(Action onEfa, Action onEfaOnly, Action onBranch, Action onTrunk, Action<string> otherwise)
    {
        if (this == Efa) onEfa();
        else if (this == EfaOnly) onEfaOnly();
        else if (this == Branch) onBranch();
        else if (this == Trunk) onTrunk();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of the resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeIpamAddressHistoryRecord>))]
public sealed class ResourceTypeIpamAddressHistoryRecord : OpenStringEnum<ResourceTypeIpamAddressHistoryRecord>
{
    private ResourceTypeIpamAddressHistoryRecord(string value) : base(value)
    {
    }

    public static readonly ResourceTypeIpamAddressHistoryRecord Eip = new("eip");

    public static readonly ResourceTypeIpamAddressHistoryRecord Vpc = new("vpc");

    public static readonly ResourceTypeIpamAddressHistoryRecord Subnet = new("subnet");

    public static readonly ResourceTypeIpamAddressHistoryRecord NetworkInterface = new("network-interface");

    public static readonly ResourceTypeIpamAddressHistoryRecord Instance = new("instance");

    public TResult Match<TResult>(Func<TResult> onEip,
        Func<TResult> onVpc,
        Func<TResult> onSubnet,
        Func<TResult> onNetworkInterface,
        Func<TResult> onInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eip => onEip(),
            _ when this == Vpc => onVpc(),
            _ when this == Subnet => onSubnet(),
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == Instance => onInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onEip,
        Action onVpc,
        Action onSubnet,
        Action onNetworkInterface,
        Action onInstance,
        Action<string> otherwise)
    {
        if (this == Eip) onEip();
        else if (this == Vpc) onVpc();
        else if (this == Subnet) onSubnet();
        else if (this == NetworkInterface) onNetworkInterface();
        else if (this == Instance) onInstance();
        else otherwise(Value);
    }
}

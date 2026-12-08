using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi>))]
public sealed class RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi : OpenStringEnum<RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi>
{
    private RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi(string value) : base(value)
    {
    }

    public static readonly RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi PacketLength = new(
        "packet-length");

    public static readonly RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi Description = new("description");

    public static readonly RemoveFieldAmazonElasticComputeCloudTrafficMirrorSessionApi VirtualNetworkId = new(
        "virtual-network-id");

    public TResult Match<TResult>(Func<TResult> onPacketLength,
        Func<TResult> onDescription,
        Func<TResult> onVirtualNetworkId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PacketLength => onPacketLength(),
            _ when this == Description => onDescription(),
            _ when this == VirtualNetworkId => onVirtualNetworkId(),
            _ => otherwise(Value)
        };

    public void Match(Action onPacketLength, Action onDescription, Action onVirtualNetworkId, Action<string> otherwise)
    {
        if (this == PacketLength) onPacketLength();
        else if (this == Description) onDescription();
        else if (this == VirtualNetworkId) onVirtualNetworkId();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The desired bandwidth specification for the VPN tunnel, used when creating or modifying VPN connection options to set the tunnel's throughput capacity. standard supports up to 1.25 Gbps per tunnel, while large supports up to 5 Gbps per tunnel. The default value is standard. Existing VPN connections without a bandwidth setting will automatically default to standard.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TunnelBandwidthAmazonElasticComputeCloudVpnConnectionApi>))]
public sealed class TunnelBandwidthAmazonElasticComputeCloudVpnConnectionApi : OpenStringEnum<TunnelBandwidthAmazonElasticComputeCloudVpnConnectionApi>
{
    private TunnelBandwidthAmazonElasticComputeCloudVpnConnectionApi(string value) : base(value)
    {
    }

    public static readonly TunnelBandwidthAmazonElasticComputeCloudVpnConnectionApi Standard = new("standard");

    public static readonly TunnelBandwidthAmazonElasticComputeCloudVpnConnectionApi Large = new("large");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onLarge, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Large => onLarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onLarge, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Large) onLarge();
        else otherwise(Value);
    }
}

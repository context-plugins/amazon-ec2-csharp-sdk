using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The configured bandwidth for the VPN tunnel. Represents the current throughput capacity setting for the tunnel connection. standard tunnel bandwidth supports up to 1.25 Gbps per tunnel while large supports up to 5 Gbps per tunnel. If no tunnel bandwidth was specified for the connection, standard is used as the default value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TunnelBandwidthVpnConnectionOptions>))]
public sealed class TunnelBandwidthVpnConnectionOptions : OpenStringEnum<TunnelBandwidthVpnConnectionOptions>
{
    private TunnelBandwidthVpnConnectionOptions(string value) : base(value)
    {
    }

    public static readonly TunnelBandwidthVpnConnectionOptions Standard = new("standard");

    public static readonly TunnelBandwidthVpnConnectionOptions Large = new("large");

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

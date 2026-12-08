using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The desired bandwidth specification for the VPN connection. standard supports up to 1.25 Gbps per tunnel, while large supports up to 5 Gbps per tunnel. Large bandwidth is only available for VPN connections attached to a transit gateway or to Cloud WAN. The default value is standard.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TunnelBandwidth>))]
public sealed class TunnelBandwidth : OpenStringEnum<TunnelBandwidth>
{
    private TunnelBandwidth(string value) : base(value)
    {
    }

    public static readonly TunnelBandwidth Standard = new("standard");

    public static readonly TunnelBandwidth Large = new("large");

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

using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The liveness detection protocol used for the BGP peer. The requested liveness detection protocol for the BGP peer. bgp-keepalive: The standard BGP keep alive mechanism (RFC4271) that is stable but may take longer to fail-over in cases of network impact or router failure. bfd: An additional Bidirectional Forwarding Detection (BFD) protocol (RFC5880) that enables fast failover by using more sensitive liveness detection. Defaults to bgp-keepalive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PeerLivenessDetectionRouteServerBgpOptions>))]
public sealed class PeerLivenessDetectionRouteServerBgpOptions : OpenStringEnum<PeerLivenessDetectionRouteServerBgpOptions>
{
    private PeerLivenessDetectionRouteServerBgpOptions(string value) : base(value)
    {
    }

    public static readonly PeerLivenessDetectionRouteServerBgpOptions Bfd = new("bfd");

    public static readonly PeerLivenessDetectionRouteServerBgpOptions BgpKeepalive = new("bgp-keepalive");

    public TResult Match<TResult>(Func<TResult> onBfd, Func<TResult> onBgpKeepalive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bfd => onBfd(),
            _ when this == BgpKeepalive => onBgpKeepalive(),
            _ => otherwise(Value)
        };

    public void Match(Action onBfd, Action onBgpKeepalive, Action<string> otherwise)
    {
        if (this == Bfd) onBfd();
        else if (this == BgpKeepalive) onBgpKeepalive();
        else otherwise(Value);
    }
}

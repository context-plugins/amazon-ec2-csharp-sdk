using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpnConnectionOptionsSpecification
{
    /// <summary>
    /// Indicate whether to enable acceleration for the VPN connection. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableAcceleration")]
    public bool? EnableAcceleration { get; init; }

    /// <summary>
    /// Indicate whether the VPN tunnels process IPv4 or IPv6 traffic. Default: ipv4
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelInsideIpVersion")]
    public TunnelInsideIpVersionAmazonElasticComputeCloudVpnConnectionApi? TunnelInsideIpVersion { get; init; }

    /// <summary>
    /// The tunnel options for the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelOptions")]
    public IReadOnlyList<VpnTunnelOptionsSpecification>? TunnelOptions { get; init; }

    /// <summary>
    /// The IPv4 CIDR on the customer gateway (on-premises) side of the VPN connection. Default: 0.0.0.0/0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalIpv4NetworkCidr")]
    public string? LocalIpv4NetworkCidr { get; init; }

    /// <summary>
    /// The IPv4 CIDR on the Amazon Web Services side of the VPN connection. Default: 0.0.0.0/0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpv4NetworkCidr")]
    public string? RemoteIpv4NetworkCidr { get; init; }

    /// <summary>
    /// The IPv6 CIDR on the customer gateway (on-premises) side of the VPN connection. Default: ::/0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalIpv6NetworkCidr")]
    public string? LocalIpv6NetworkCidr { get; init; }

    /// <summary>
    /// The IPv6 CIDR on the Amazon Web Services side of the VPN connection. Default: ::/0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpv6NetworkCidr")]
    public string? RemoteIpv6NetworkCidr { get; init; }

    /// <summary>
    /// The type of IP address assigned to the outside interface of the customer gateway device. Valid values: PrivateIpv4 | PublicIpv4 | Ipv6 Default: PublicIpv4
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutsideIpAddressType")]
    public string? OutsideIpAddressType { get; init; }

    /// <summary>
    /// The transit gateway attachment ID to use for the VPN tunnel. Required if OutsideIpAddressType is set to PrivateIpv4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransportTransitGatewayAttachmentId")]
    public string? TransportTransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The desired bandwidth specification for the VPN tunnel, used when creating or modifying VPN connection options to set the tunnel's throughput capacity. standard supports up to 1.25 Gbps per tunnel, while large supports up to 5 Gbps per tunnel. The default value is standard. Existing VPN connections without a bandwidth setting will automatically default to standard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelBandwidth")]
    public TunnelBandwidthAmazonElasticComputeCloudVpnConnectionApi? TunnelBandwidth { get; init; }

    /// <summary>
    /// Indicate whether the VPN connection uses static routes only. If you are creating a VPN connection for a device that does not support BGP, you must specify true. Use CreateVpnConnectionRoute to create a static route. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticRoutesOnly")]
    public bool? StaticRoutesOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpnConnectionOptionsSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnableAcceleration.ValueEquals(other.EnableAcceleration)
            && TunnelInsideIpVersion.ValueEquals(other.TunnelInsideIpVersion)
            && TunnelOptions.ValueEquals(other.TunnelOptions)
            && LocalIpv4NetworkCidr.ValueEquals(other.LocalIpv4NetworkCidr)
            && RemoteIpv4NetworkCidr.ValueEquals(other.RemoteIpv4NetworkCidr)
            && LocalIpv6NetworkCidr.ValueEquals(other.LocalIpv6NetworkCidr)
            && RemoteIpv6NetworkCidr.ValueEquals(other.RemoteIpv6NetworkCidr)
            && OutsideIpAddressType.ValueEquals(other.OutsideIpAddressType)
            && TransportTransitGatewayAttachmentId.ValueEquals(other.TransportTransitGatewayAttachmentId)
            && TunnelBandwidth.ValueEquals(other.TunnelBandwidth)
            && StaticRoutesOnly.ValueEquals(other.StaticRoutesOnly)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnableAcceleration);
        hash.AddValue(TunnelInsideIpVersion);
        hash.AddValue(TunnelOptions);
        hash.AddValue(LocalIpv4NetworkCidr);
        hash.AddValue(RemoteIpv4NetworkCidr);
        hash.AddValue(LocalIpv6NetworkCidr);
        hash.AddValue(RemoteIpv6NetworkCidr);
        hash.AddValue(OutsideIpAddressType);
        hash.AddValue(TransportTransitGatewayAttachmentId);
        hash.AddValue(TunnelBandwidth);
        hash.AddValue(StaticRoutesOnly);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpnConnectionOptionsAmazonElasticComputeCloudVpnConnectionApi
{
    /// <summary>
    /// Indicates whether acceleration is enabled for the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableAcceleration")]
    public bool? EnableAcceleration { get; init; }

    /// <summary>
    /// Indicates whether the VPN connection uses static routes only. Static routes must be used for devices that don't support BGP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticRoutesOnly")]
    public bool? StaticRoutesOnly { get; init; }

    /// <summary>
    /// The IPv4 CIDR on the customer gateway (on-premises) side of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalIpv4NetworkCidr")]
    public string? LocalIpv4NetworkCidr { get; init; }

    /// <summary>
    /// The IPv4 CIDR on the Amazon Web Services side of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpv4NetworkCidr")]
    public string? RemoteIpv4NetworkCidr { get; init; }

    /// <summary>
    /// The IPv6 CIDR on the customer gateway (on-premises) side of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalIpv6NetworkCidr")]
    public string? LocalIpv6NetworkCidr { get; init; }

    /// <summary>
    /// The IPv6 CIDR on the Amazon Web Services side of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpv6NetworkCidr")]
    public string? RemoteIpv6NetworkCidr { get; init; }

    /// <summary>
    /// The type of IPv4 address assigned to the outside interface of the customer gateway. Valid values: PrivateIpv4 | PublicIpv4 | Ipv6 Default: PublicIpv4
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutsideIpAddressType")]
    public string? OutsideIpAddressType { get; init; }

    /// <summary>
    /// The transit gateway attachment ID in use for the VPN tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransportTransitGatewayAttachmentId")]
    public string? TransportTransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// Indicates whether the VPN tunnels process IPv4 or IPv6 traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelInsideIpVersion")]
    public TunnelInsideIpVersionVpnConnectionOptions? TunnelInsideIpVersion { get; init; }

    /// <summary>
    /// Indicates the VPN tunnel options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelOptions")]
    public IReadOnlyList<TunnelOption>? TunnelOptions { get; init; }

    /// <summary>
    /// The configured bandwidth for the VPN tunnel. Represents the current throughput capacity setting for the tunnel connection. standard tunnel bandwidth supports up to 1.25 Gbps per tunnel while large supports up to 5 Gbps per tunnel. If no tunnel bandwidth was specified for the connection, standard is used as the default value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TunnelBandwidth")]
    public TunnelBandwidthVpnConnectionOptions? TunnelBandwidth { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpnConnectionOptionsAmazonElasticComputeCloudVpnConnectionApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnableAcceleration.ValueEquals(other.EnableAcceleration)
            && StaticRoutesOnly.ValueEquals(other.StaticRoutesOnly)
            && LocalIpv4NetworkCidr.ValueEquals(other.LocalIpv4NetworkCidr)
            && RemoteIpv4NetworkCidr.ValueEquals(other.RemoteIpv4NetworkCidr)
            && LocalIpv6NetworkCidr.ValueEquals(other.LocalIpv6NetworkCidr)
            && RemoteIpv6NetworkCidr.ValueEquals(other.RemoteIpv6NetworkCidr)
            && OutsideIpAddressType.ValueEquals(other.OutsideIpAddressType)
            && TransportTransitGatewayAttachmentId.ValueEquals(other.TransportTransitGatewayAttachmentId)
            && TunnelInsideIpVersion.ValueEquals(other.TunnelInsideIpVersion)
            && TunnelOptions.ValueEquals(other.TunnelOptions)
            && TunnelBandwidth.ValueEquals(other.TunnelBandwidth)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnableAcceleration);
        hash.AddValue(StaticRoutesOnly);
        hash.AddValue(LocalIpv4NetworkCidr);
        hash.AddValue(RemoteIpv4NetworkCidr);
        hash.AddValue(LocalIpv6NetworkCidr);
        hash.AddValue(RemoteIpv6NetworkCidr);
        hash.AddValue(OutsideIpAddressType);
        hash.AddValue(TransportTransitGatewayAttachmentId);
        hash.AddValue(TunnelInsideIpVersion);
        hash.AddValue(TunnelOptions);
        hash.AddValue(TunnelBandwidth);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

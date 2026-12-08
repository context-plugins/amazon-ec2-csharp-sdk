using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ClientVpnEndpoint
{
    /// <summary>
    /// The ID of the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpnEndpointId")]
    public string? ClientVpnEndpointId { get; init; }

    /// <summary>
    /// A brief description of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public ClientVpnEndpointStatus? Status { get; init; }

    /// <summary>
    /// The date and time the Client VPN endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public string? CreationTime { get; init; }

    /// <summary>
    /// The date and time the Client VPN endpoint was deleted, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionTime")]
    public string? DeletionTime { get; init; }

    /// <summary>
    /// The DNS name to be used by clients when connecting to the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsName")]
    public string? DnsName { get; init; }

    /// <summary>
    /// The IPv4 address range, in CIDR notation, from which client IP addresses are assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCidrBlock")]
    public string? ClientCidrBlock { get; init; }

    /// <summary>
    /// Information about the DNS servers to be used for DNS resolution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsServers")]
    public IReadOnlyList<string>? DnsServers { get; init; }

    /// <summary>
    /// Indicates whether split-tunnel is enabled in the Client VPN endpoint. For information about split-tunnel VPN endpoints, see Split-Tunnel Client VPN endpoint in the Client VPN Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SplitTunnel")]
    public bool? SplitTunnel { get; init; }

    /// <summary>
    /// The protocol used by the VPN session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnProtocol")]
    public VpnProtocol? VpnProtocol { get; init; }

    /// <summary>
    /// The transport protocol used by the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransportProtocol")]
    public TransportProtocol? TransportProtocol { get; init; }

    /// <summary>
    /// The port number for the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnPort")]
    public int? VpnPort { get; init; }

    /// <summary>
    /// Information about the associated target networks. A target network is a subnet in a VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedTargetNetworks")]
    public IReadOnlyList<AssociatedTargetNetwork>? AssociatedTargetNetworks { get; init; }

    /// <summary>
    /// The ARN of the server certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerCertificateArn")]
    public string? ServerCertificateArn { get; init; }

    /// <summary>
    /// Information about the authentication method used by the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationOptions")]
    public IReadOnlyList<ClientVpnAuthentication>? AuthenticationOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionLogOptions")]
    public ConnectionLogResponseOptions? ConnectionLogOptions { get; init; }

    /// <summary>
    /// Any tags assigned to the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The IDs of the security groups for the target network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The URL of the self-service portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfServicePortalUrl")]
    public string? SelfServicePortalUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientConnectOptions")]
    public ClientConnectResponseOptions? ClientConnectOptions { get; init; }

    /// <summary>
    /// The maximum VPN session duration time in hours. Valid values: 8 | 10 | 12 | 24 Default value: 24
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTimeoutHours")]
    public int? SessionTimeoutHours { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientLoginBannerOptions")]
    public ClientLoginBannerResponseOptions? ClientLoginBannerOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRouteEnforcementOptions")]
    public ClientRouteEnforcementResponseOptions? ClientRouteEnforcementOptions { get; init; }

    /// <summary>
    /// Indicates whether the client VPN session is disconnected after the maximum sessionTimeoutHours is reached. If true, users are prompted to reconnect client VPN. If false, client VPN attempts to reconnect automatically. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectOnSessionTimeout")]
    public bool? DisconnectOnSessionTimeout { get; init; }

    /// <summary>
    /// The IP address type of the Client VPN endpoint. Possible values are ipv4 for IPv4 addressing only, ipv6 for IPv6 addressing only, or dual-stack for both IPv4 and IPv6 addressing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointIpAddressType")]
    public EndpointIpAddressType? EndpointIpAddressType { get; init; }

    /// <summary>
    /// The IP address type of the Client VPN endpoint. Possible values are either ipv4 for IPv4 addressing only, ipv6 for IPv6 addressing only, or dual-stack for both IPv4 and IPv6 addressing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficIpAddressType")]
    public TrafficIpAddressType? TrafficIpAddressType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayConfiguration")]
    public TransitGatewayConfigurationDescribeEndpointStructure? TransitGatewayConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DevicePostureOptions")]
    public DevicePostureResponseOptions? DevicePostureOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClientVpnEndpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientVpnEndpointId.ValueEquals(other.ClientVpnEndpointId)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && CreationTime.ValueEquals(other.CreationTime)
            && DeletionTime.ValueEquals(other.DeletionTime)
            && DnsName.ValueEquals(other.DnsName)
            && ClientCidrBlock.ValueEquals(other.ClientCidrBlock)
            && DnsServers.ValueEquals(other.DnsServers)
            && SplitTunnel.ValueEquals(other.SplitTunnel)
            && VpnProtocol.ValueEquals(other.VpnProtocol)
            && TransportProtocol.ValueEquals(other.TransportProtocol)
            && VpnPort.ValueEquals(other.VpnPort)
            && AssociatedTargetNetworks.ValueEquals(other.AssociatedTargetNetworks)
            && ServerCertificateArn.ValueEquals(other.ServerCertificateArn)
            && AuthenticationOptions.ValueEquals(other.AuthenticationOptions)
            && ConnectionLogOptions.ValueEquals(other.ConnectionLogOptions)
            && Tags.ValueEquals(other.Tags)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && VpcId.ValueEquals(other.VpcId)
            && SelfServicePortalUrl.ValueEquals(other.SelfServicePortalUrl)
            && ClientConnectOptions.ValueEquals(other.ClientConnectOptions)
            && SessionTimeoutHours.ValueEquals(other.SessionTimeoutHours)
            && ClientLoginBannerOptions.ValueEquals(other.ClientLoginBannerOptions)
            && ClientRouteEnforcementOptions.ValueEquals(other.ClientRouteEnforcementOptions)
            && DisconnectOnSessionTimeout.ValueEquals(other.DisconnectOnSessionTimeout)
            && EndpointIpAddressType.ValueEquals(other.EndpointIpAddressType)
            && TrafficIpAddressType.ValueEquals(other.TrafficIpAddressType)
            && TransitGatewayConfiguration.ValueEquals(other.TransitGatewayConfiguration)
            && DevicePostureOptions.ValueEquals(other.DevicePostureOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientVpnEndpointId);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(CreationTime);
        hash.AddValue(DeletionTime);
        hash.AddValue(DnsName);
        hash.AddValue(ClientCidrBlock);
        hash.AddValue(DnsServers);
        hash.AddValue(SplitTunnel);
        hash.AddValue(VpnProtocol);
        hash.AddValue(TransportProtocol);
        hash.AddValue(VpnPort);
        hash.AddValue(AssociatedTargetNetworks);
        hash.AddValue(ServerCertificateArn);
        hash.AddValue(AuthenticationOptions);
        hash.AddValue(ConnectionLogOptions);
        hash.AddValue(Tags);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(VpcId);
        hash.AddValue(SelfServicePortalUrl);
        hash.AddValue(ClientConnectOptions);
        hash.AddValue(SessionTimeoutHours);
        hash.AddValue(ClientLoginBannerOptions);
        hash.AddValue(ClientRouteEnforcementOptions);
        hash.AddValue(DisconnectOnSessionTimeout);
        hash.AddValue(EndpointIpAddressType);
        hash.AddValue(TrafficIpAddressType);
        hash.AddValue(TransitGatewayConfiguration);
        hash.AddValue(DevicePostureOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

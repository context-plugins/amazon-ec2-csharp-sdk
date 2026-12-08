using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateClientVpnEndpointRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateClientVpnEndpoint";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IPv4 address range, in CIDR notation, from which to assign client IP addresses. The address range cannot overlap with the local CIDR of the VPC in which the associated subnet is located, or the routes that you add manually. The address range cannot be changed after the Client VPN endpoint has been created. Client CIDR range must have a size of at least /22 and must not be greater than /12.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCidrBlock")]
    public string? ClientCidrBlock { get; init; }

    /// <summary>
    /// The ARN of the server certificate. For more information, see the Certificate Manager User Guide.
    /// </summary>
    [JsonPropertyName("ServerCertificateArn")]
    public required string ServerCertificateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about the authentication method to be used to authenticate clients.
    /// </summary>
    [JsonPropertyName("AuthenticationOptions")]
    public required IReadOnlyList<ClientVpnAuthenticationRequest> AuthenticationOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ConnectionLogOptions")]
    public required ConnectionLogOptions ConnectionLogOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about the DNS servers to be used for DNS resolution. A Client VPN endpoint can have up to two DNS servers. If no DNS server is specified, the DNS address configured on the device is used for the DNS server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsServers")]
    public IReadOnlyList<string>? DnsServers { get; init; }

    /// <summary>
    /// The transport protocol to be used by the VPN session. Default value: udp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransportProtocol")]
    public TransportProtocolVariantYsdnvu? TransportProtocol { get; init; }

    /// <summary>
    /// The port number to assign to the Client VPN endpoint for TCP and UDP traffic. Valid Values: 443 | 1194 Default Value: 443
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnPort")]
    public int? VpnPort { get; init; }

    /// <summary>
    /// A brief description of the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether split-tunnel is enabled on the Client VPN endpoint. By default, split-tunnel on a VPN endpoint is disabled. For information about split-tunnel VPN endpoints, see Split-tunnel Client VPN endpoint in the Client VPN Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SplitTunnel")]
    public bool? SplitTunnel { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The tags to apply to the Client VPN endpoint during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// The IDs of one or more security groups to apply to the target network. You must also specify the ID of the VPC that contains the security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The ID of the VPC to associate with the Client VPN endpoint. If no security group IDs are specified in the request, the default security group for the VPC is applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Specify whether to enable the self-service portal for the Client VPN endpoint. Default Value: enabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfServicePortal")]
    public SelfServicePortal? SelfServicePortal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientConnectOptions")]
    public ClientConnectOptions? ClientConnectOptions { get; init; }

    /// <summary>
    /// The maximum VPN session duration time in hours. Valid values: 8 | 10 | 12 | 24 Default value: 24
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTimeoutHours")]
    public int? SessionTimeoutHours { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientLoginBannerOptions")]
    public ClientLoginBannerOptions? ClientLoginBannerOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRouteEnforcementOptions")]
    public ClientRouteEnforcementOptions? ClientRouteEnforcementOptions { get; init; }

    /// <summary>
    /// Indicates whether the client VPN session is disconnected after the maximum timeout specified in SessionTimeoutHours is reached. If true, users are prompted to reconnect client VPN. If false, client VPN attempts to reconnect automatically. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectOnSessionTimeout")]
    public bool? DisconnectOnSessionTimeout { get; init; }

    /// <summary>
    /// The IP address type for the Client VPN endpoint. Valid values are ipv4 (default) for IPv4 addressing only, ipv6 for IPv6 addressing only, or dual-stack for both IPv4 and IPv6 addressing. When set to dual-stack, clients can connect to the endpoint using either IPv4 or IPv6 addresses..
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointIpAddressType")]
    public EndpointIpAddressTypeVariantCrqell? EndpointIpAddressType { get; init; }

    /// <summary>
    /// The IP address type for traffic within the Client VPN tunnel. Valid values are ipv4 (default) for IPv4 traffic only, ipv6 for IPv6 addressing only, or dual-stack for both IPv4 and IPv6 traffic. When set to dual-stack, clients can access both IPv4 and IPv6 resources through the VPN .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficIpAddressType")]
    public TrafficIpAddressTypeVariantNcrhjm? TrafficIpAddressType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayConfiguration")]
    public TransitGatewayConfigurationInputStructure? TransitGatewayConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DevicePostureOptions")]
    public DevicePostureOptions? DevicePostureOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateClientVpnEndpointRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ClientCidrBlock.ValueEquals(other.ClientCidrBlock)
            && ServerCertificateArn.ValueEquals(other.ServerCertificateArn)
            && AuthenticationOptions.ValueEquals(other.AuthenticationOptions)
            && ConnectionLogOptions.ValueEquals(other.ConnectionLogOptions)
            && DnsServers.ValueEquals(other.DnsServers)
            && TransportProtocol.ValueEquals(other.TransportProtocol)
            && VpnPort.ValueEquals(other.VpnPort)
            && Description.ValueEquals(other.Description)
            && SplitTunnel.ValueEquals(other.SplitTunnel)
            && DryRun.ValueEquals(other.DryRun)
            && ClientToken.ValueEquals(other.ClientToken)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && VpcId.ValueEquals(other.VpcId)
            && SelfServicePortal.ValueEquals(other.SelfServicePortal)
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
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ClientCidrBlock);
        hash.AddValue(ServerCertificateArn);
        hash.AddValue(AuthenticationOptions);
        hash.AddValue(ConnectionLogOptions);
        hash.AddValue(DnsServers);
        hash.AddValue(TransportProtocol);
        hash.AddValue(VpnPort);
        hash.AddValue(Description);
        hash.AddValue(SplitTunnel);
        hash.AddValue(DryRun);
        hash.AddValue(ClientToken);
        hash.AddValue(TagSpecifications);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(VpcId);
        hash.AddValue(SelfServicePortal);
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

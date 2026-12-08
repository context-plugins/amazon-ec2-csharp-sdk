using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyClientVpnEndpointRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyClientVpnEndpoint";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Client VPN endpoint to modify.
    /// </summary>
    [JsonPropertyName("ClientVpnEndpointId")]
    public required string ClientVpnEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the server certificate to be used. The server certificate must be provisioned in Certificate Manager (ACM).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerCertificateArn")]
    public string? ServerCertificateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionLogOptions")]
    public ConnectionLogOptions? ConnectionLogOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsServers")]
    public DnsServersOptionsModifyStructure? DnsServers { get; init; }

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
    /// Indicates whether the VPN is split-tunnel. For information about split-tunnel VPN endpoints, see Split-tunnel Client VPN endpoint in the Client VPN Administrator Guide.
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
    /// The IDs of one or more security groups to apply to the target network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The ID of the VPC to associate with the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Specify whether to enable the self-service portal for the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfServicePortal")]
    public SelfServicePortalVariantQfajct? SelfServicePortal { get; init; }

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
    /// Indicates whether the client VPN session is disconnected after the maximum timeout specified in sessionTimeoutHours is reached. If true, users are prompted to reconnect client VPN. If false, client VPN attempts to reconnect automatically. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisconnectOnSessionTimeout")]
    public bool? DisconnectOnSessionTimeout { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayConfiguration")]
    public TransitGatewayConfigurationInputStructure? TransitGatewayConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DevicePostureOptions")]
    public DevicePostureOptions? DevicePostureOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyClientVpnEndpointRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ClientVpnEndpointId.ValueEquals(other.ClientVpnEndpointId)
            && ServerCertificateArn.ValueEquals(other.ServerCertificateArn)
            && ConnectionLogOptions.ValueEquals(other.ConnectionLogOptions)
            && DnsServers.ValueEquals(other.DnsServers)
            && VpnPort.ValueEquals(other.VpnPort)
            && Description.ValueEquals(other.Description)
            && SplitTunnel.ValueEquals(other.SplitTunnel)
            && DryRun.ValueEquals(other.DryRun)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && VpcId.ValueEquals(other.VpcId)
            && SelfServicePortal.ValueEquals(other.SelfServicePortal)
            && ClientConnectOptions.ValueEquals(other.ClientConnectOptions)
            && SessionTimeoutHours.ValueEquals(other.SessionTimeoutHours)
            && ClientLoginBannerOptions.ValueEquals(other.ClientLoginBannerOptions)
            && ClientRouteEnforcementOptions.ValueEquals(other.ClientRouteEnforcementOptions)
            && DisconnectOnSessionTimeout.ValueEquals(other.DisconnectOnSessionTimeout)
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
        hash.AddValue(ClientVpnEndpointId);
        hash.AddValue(ServerCertificateArn);
        hash.AddValue(ConnectionLogOptions);
        hash.AddValue(DnsServers);
        hash.AddValue(VpnPort);
        hash.AddValue(Description);
        hash.AddValue(SplitTunnel);
        hash.AddValue(DryRun);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(VpcId);
        hash.AddValue(SelfServicePortal);
        hash.AddValue(ClientConnectOptions);
        hash.AddValue(SessionTimeoutHours);
        hash.AddValue(ClientLoginBannerOptions);
        hash.AddValue(ClientRouteEnforcementOptions);
        hash.AddValue(DisconnectOnSessionTimeout);
        hash.AddValue(TransitGatewayConfiguration);
        hash.AddValue(DevicePostureOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

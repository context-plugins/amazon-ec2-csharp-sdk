using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpnConnectionAmazonElasticComputeCloudVpnConnectionApi
{
    /// <summary>
    /// The category of the VPN connection. A value of VPN indicates an Amazon Web Services VPN connection. A value of VPN-Classic indicates an Amazon Web Services Classic VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Category")]
    public string? Category { get; init; }

    /// <summary>
    /// The ID of the transit gateway associated with the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The ID of the VPN concentrator associated with the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnConcentratorId")]
    public string? VpnConcentratorId { get; init; }

    /// <summary>
    /// The ARN of the core network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkArn")]
    public string? CoreNetworkArn { get; init; }

    /// <summary>
    /// The ARN of the core network attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoreNetworkAttachmentArn")]
    public string? CoreNetworkAttachmentArn { get; init; }

    /// <summary>
    /// The current state of the gateway association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayAssociationState")]
    public GatewayAssociationState? GatewayAssociationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public VpnConnectionOptionsAmazonElasticComputeCloudVpnConnectionApi? Options { get; init; }

    /// <summary>
    /// The static routes associated with the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Routes")]
    public IReadOnlyList<VpnStaticRoute>? Routes { get; init; }

    /// <summary>
    /// Any tags assigned to the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Information about the VPN tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VgwTelemetry")]
    public IReadOnlyList<VgwTelemetry>? VgwTelemetry { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Secrets Manager secret storing the pre-shared key(s) for the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreSharedKeyArn")]
    public string? PreSharedKeyArn { get; init; }

    /// <summary>
    /// The ID of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnConnectionId")]
    public string? VpnConnectionId { get; init; }

    /// <summary>
    /// The current state of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVpnConnection? State { get; init; }

    /// <summary>
    /// The configuration information for the VPN connection's customer gateway (in the native XML format). This element is always present in the CreateVpnConnection response; however, it's present in the DescribeVpnConnections response only if the VPN connection is in the pending or available state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerGatewayConfiguration")]
    public string? CustomerGatewayConfiguration { get; init; }

    /// <summary>
    /// The type of VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVpnConnection? Type { get; init; }

    /// <summary>
    /// The ID of the customer gateway at your end of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerGatewayId")]
    public string? CustomerGatewayId { get; init; }

    /// <summary>
    /// The ID of the virtual private gateway at the Amazon Web Services side of the VPN connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnGatewayId")]
    public string? VpnGatewayId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpnConnectionAmazonElasticComputeCloudVpnConnectionApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Category.ValueEquals(other.Category)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && VpnConcentratorId.ValueEquals(other.VpnConcentratorId)
            && CoreNetworkArn.ValueEquals(other.CoreNetworkArn)
            && CoreNetworkAttachmentArn.ValueEquals(other.CoreNetworkAttachmentArn)
            && GatewayAssociationState.ValueEquals(other.GatewayAssociationState)
            && Options.ValueEquals(other.Options)
            && Routes.ValueEquals(other.Routes)
            && Tags.ValueEquals(other.Tags)
            && VgwTelemetry.ValueEquals(other.VgwTelemetry)
            && PreSharedKeyArn.ValueEquals(other.PreSharedKeyArn)
            && VpnConnectionId.ValueEquals(other.VpnConnectionId)
            && State.ValueEquals(other.State)
            && CustomerGatewayConfiguration.ValueEquals(other.CustomerGatewayConfiguration)
            && Type.ValueEquals(other.Type)
            && CustomerGatewayId.ValueEquals(other.CustomerGatewayId)
            && VpnGatewayId.ValueEquals(other.VpnGatewayId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Category);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(VpnConcentratorId);
        hash.AddValue(CoreNetworkArn);
        hash.AddValue(CoreNetworkAttachmentArn);
        hash.AddValue(GatewayAssociationState);
        hash.AddValue(Options);
        hash.AddValue(Routes);
        hash.AddValue(Tags);
        hash.AddValue(VgwTelemetry);
        hash.AddValue(PreSharedKeyArn);
        hash.AddValue(VpnConnectionId);
        hash.AddValue(State);
        hash.AddValue(CustomerGatewayConfiguration);
        hash.AddValue(Type);
        hash.AddValue(CustomerGatewayId);
        hash.AddValue(VpnGatewayId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LocalGatewayVirtualInterface
{
    /// <summary>
    /// The ID of the virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceId")]
    public string? LocalGatewayVirtualInterfaceId { get; init; }

    /// <summary>
    /// The ID of the local gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayId")]
    public string? LocalGatewayId { get; init; }

    /// <summary>
    /// The ID of the local gateway virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceGroupId")]
    public string? LocalGatewayVirtualInterfaceGroupId { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the local gateway virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceArn")]
    public string? LocalGatewayVirtualInterfaceArn { get; init; }

    /// <summary>
    /// The Outpost LAG ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostLagId")]
    public string? OutpostLagId { get; init; }

    /// <summary>
    /// The ID of the VLAN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vlan")]
    public int? Vlan { get; init; }

    /// <summary>
    /// The local address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalAddress")]
    public string? LocalAddress { get; init; }

    /// <summary>
    /// The peer address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAddress")]
    public string? PeerAddress { get; init; }

    /// <summary>
    /// The Border Gateway Protocol (BGP) Autonomous System Number (ASN) of the local gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalBgpAsn")]
    public int? LocalBgpAsn { get; init; }

    /// <summary>
    /// The peer BGP ASN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerBgpAsn")]
    public int? PeerBgpAsn { get; init; }

    /// <summary>
    /// The extended 32-bit ASN of the BGP peer for use with larger ASN values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerBgpAsnExtended")]
    public int? PeerBgpAsnExtended { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the local gateway virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The tags assigned to the virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The current state of the local gateway virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationState")]
    public ConfigurationState? ConfigurationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LocalGatewayVirtualInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocalGatewayVirtualInterfaceId.ValueEquals(other.LocalGatewayVirtualInterfaceId)
            && LocalGatewayId.ValueEquals(other.LocalGatewayId)
            && LocalGatewayVirtualInterfaceGroupId.ValueEquals(other.LocalGatewayVirtualInterfaceGroupId)
            && LocalGatewayVirtualInterfaceArn.ValueEquals(other.LocalGatewayVirtualInterfaceArn)
            && OutpostLagId.ValueEquals(other.OutpostLagId)
            && Vlan.ValueEquals(other.Vlan)
            && LocalAddress.ValueEquals(other.LocalAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && LocalBgpAsn.ValueEquals(other.LocalBgpAsn)
            && PeerBgpAsn.ValueEquals(other.PeerBgpAsn)
            && PeerBgpAsnExtended.ValueEquals(other.PeerBgpAsnExtended)
            && OwnerId.ValueEquals(other.OwnerId)
            && Tags.ValueEquals(other.Tags)
            && ConfigurationState.ValueEquals(other.ConfigurationState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocalGatewayVirtualInterfaceId);
        hash.AddValue(LocalGatewayId);
        hash.AddValue(LocalGatewayVirtualInterfaceGroupId);
        hash.AddValue(LocalGatewayVirtualInterfaceArn);
        hash.AddValue(OutpostLagId);
        hash.AddValue(Vlan);
        hash.AddValue(LocalAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(LocalBgpAsn);
        hash.AddValue(PeerBgpAsn);
        hash.AddValue(PeerBgpAsnExtended);
        hash.AddValue(OwnerId);
        hash.AddValue(Tags);
        hash.AddValue(ConfigurationState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

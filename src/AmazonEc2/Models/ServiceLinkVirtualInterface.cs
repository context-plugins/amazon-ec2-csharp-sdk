using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ServiceLinkVirtualInterface
{
    /// <summary>
    /// The ID of the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceLinkVirtualInterfaceId")]
    public string? ServiceLinkVirtualInterfaceId { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) for the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceLinkVirtualInterfaceArn")]
    public string? ServiceLinkVirtualInterfaceArn { get; init; }

    /// <summary>
    /// The Outpost ID for the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostId")]
    public string? OutpostId { get; init; }

    /// <summary>
    /// The Outpost Amazon Resource Number (ARN) for the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the service link virtual interface..
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The IPv4 address assigned to the local gateway virtual interface on the Outpost side.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalAddress")]
    public string? LocalAddress { get; init; }

    /// <summary>
    /// The IPv4 peer address for the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAddress")]
    public string? PeerAddress { get; init; }

    /// <summary>
    /// The ASN for the Border Gateway Protocol (BGP) associated with the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerBgpAsn")]
    public int? PeerBgpAsn { get; init; }

    /// <summary>
    /// The virtual local area network for the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Vlan")]
    public int? Vlan { get; init; }

    /// <summary>
    /// The link aggregation group (LAG) ID for the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostLagId")]
    public string? OutpostLagId { get; init; }

    /// <summary>
    /// The tags associated with the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The current state of the service link virtual interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationState")]
    public ConfigurationStateAmazonElasticComputeCloudOperationsApi? ConfigurationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceLinkVirtualInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceLinkVirtualInterfaceId.ValueEquals(other.ServiceLinkVirtualInterfaceId)
            && ServiceLinkVirtualInterfaceArn.ValueEquals(other.ServiceLinkVirtualInterfaceArn)
            && OutpostId.ValueEquals(other.OutpostId)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && LocalAddress.ValueEquals(other.LocalAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && PeerBgpAsn.ValueEquals(other.PeerBgpAsn)
            && Vlan.ValueEquals(other.Vlan)
            && OutpostLagId.ValueEquals(other.OutpostLagId)
            && Tags.ValueEquals(other.Tags)
            && ConfigurationState.ValueEquals(other.ConfigurationState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceLinkVirtualInterfaceId);
        hash.AddValue(ServiceLinkVirtualInterfaceArn);
        hash.AddValue(OutpostId);
        hash.AddValue(OutpostArn);
        hash.AddValue(OwnerId);
        hash.AddValue(LocalAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(PeerBgpAsn);
        hash.AddValue(Vlan);
        hash.AddValue(OutpostLagId);
        hash.AddValue(Tags);
        hash.AddValue(ConfigurationState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

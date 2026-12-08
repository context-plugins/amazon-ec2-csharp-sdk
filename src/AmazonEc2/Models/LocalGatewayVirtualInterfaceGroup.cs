using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LocalGatewayVirtualInterfaceGroup
{
    /// <summary>
    /// The ID of the virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceGroupId")]
    public string? LocalGatewayVirtualInterfaceGroupId { get; init; }

    /// <summary>
    /// The IDs of the virtual interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceIds")]
    public IReadOnlyList<string>? LocalGatewayVirtualInterfaceIds { get; init; }

    /// <summary>
    /// The ID of the local gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayId")]
    public string? LocalGatewayId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the local gateway virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The Autonomous System Number(ASN) for the local Border Gateway Protocol (BGP).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalBgpAsn")]
    public int? LocalBgpAsn { get; init; }

    /// <summary>
    /// The extended 32-bit ASN for the local BGP configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalBgpAsnExtended")]
    public int? LocalBgpAsnExtended { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the local gateway virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceGroupArn")]
    public string? LocalGatewayVirtualInterfaceGroupArn { get; init; }

    /// <summary>
    /// The tags assigned to the virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The current state of the local gateway virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationState")]
    public ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi? ConfigurationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LocalGatewayVirtualInterfaceGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocalGatewayVirtualInterfaceGroupId.ValueEquals(other.LocalGatewayVirtualInterfaceGroupId)
            && LocalGatewayVirtualInterfaceIds.ValueEquals(other.LocalGatewayVirtualInterfaceIds)
            && LocalGatewayId.ValueEquals(other.LocalGatewayId)
            && OwnerId.ValueEquals(other.OwnerId)
            && LocalBgpAsn.ValueEquals(other.LocalBgpAsn)
            && LocalBgpAsnExtended.ValueEquals(other.LocalBgpAsnExtended)
            && LocalGatewayVirtualInterfaceGroupArn.ValueEquals(other.LocalGatewayVirtualInterfaceGroupArn)
            && Tags.ValueEquals(other.Tags)
            && ConfigurationState.ValueEquals(other.ConfigurationState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocalGatewayVirtualInterfaceGroupId);
        hash.AddValue(LocalGatewayVirtualInterfaceIds);
        hash.AddValue(LocalGatewayId);
        hash.AddValue(OwnerId);
        hash.AddValue(LocalBgpAsn);
        hash.AddValue(LocalBgpAsnExtended);
        hash.AddValue(LocalGatewayVirtualInterfaceGroupArn);
        hash.AddValue(Tags);
        hash.AddValue(ConfigurationState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record LocalGatewayRouteTableVirtualInterfaceGroupAssociation
{
    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableVirtualInterfaceGroupAssociationId")]
    public string? LocalGatewayRouteTableVirtualInterfaceGroupAssociationId { get; init; }

    /// <summary>
    /// The ID of the virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceGroupId")]
    public string? LocalGatewayVirtualInterfaceGroupId { get; init; }

    /// <summary>
    /// The ID of the local gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayId")]
    public string? LocalGatewayId { get; init; }

    /// <summary>
    /// The ID of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableId")]
    public string? LocalGatewayRouteTableId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the local gateway route table for the virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableArn")]
    public string? LocalGatewayRouteTableArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the local gateway virtual interface group association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The state of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The tags assigned to the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LocalGatewayRouteTableVirtualInterfaceGroupAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocalGatewayRouteTableVirtualInterfaceGroupAssociationId.ValueEquals(
                other.LocalGatewayRouteTableVirtualInterfaceGroupAssociationId)
            && LocalGatewayVirtualInterfaceGroupId.ValueEquals(other.LocalGatewayVirtualInterfaceGroupId)
            && LocalGatewayId.ValueEquals(other.LocalGatewayId)
            && LocalGatewayRouteTableId.ValueEquals(other.LocalGatewayRouteTableId)
            && LocalGatewayRouteTableArn.ValueEquals(other.LocalGatewayRouteTableArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocalGatewayRouteTableVirtualInterfaceGroupAssociationId);
        hash.AddValue(LocalGatewayVirtualInterfaceGroupId);
        hash.AddValue(LocalGatewayId);
        hash.AddValue(LocalGatewayRouteTableId);
        hash.AddValue(LocalGatewayRouteTableArn);
        hash.AddValue(OwnerId);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

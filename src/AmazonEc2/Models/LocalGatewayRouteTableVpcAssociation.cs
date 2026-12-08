using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record LocalGatewayRouteTableVpcAssociation
{
    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableVpcAssociationId")]
    public string? LocalGatewayRouteTableVpcAssociationId { get; init; }

    /// <summary>
    /// The ID of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableId")]
    public string? LocalGatewayRouteTableId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the local gateway route table for the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableArn")]
    public string? LocalGatewayRouteTableArn { get; init; }

    /// <summary>
    /// The ID of the local gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayId")]
    public string? LocalGatewayId { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the local gateway route table for the association.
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

    public virtual bool Equals(LocalGatewayRouteTableVpcAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocalGatewayRouteTableVpcAssociationId.ValueEquals(other.LocalGatewayRouteTableVpcAssociationId)
            && LocalGatewayRouteTableId.ValueEquals(other.LocalGatewayRouteTableId)
            && LocalGatewayRouteTableArn.ValueEquals(other.LocalGatewayRouteTableArn)
            && LocalGatewayId.ValueEquals(other.LocalGatewayId)
            && VpcId.ValueEquals(other.VpcId)
            && OwnerId.ValueEquals(other.OwnerId)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocalGatewayRouteTableVpcAssociationId);
        hash.AddValue(LocalGatewayRouteTableId);
        hash.AddValue(LocalGatewayRouteTableArn);
        hash.AddValue(LocalGatewayId);
        hash.AddValue(VpcId);
        hash.AddValue(OwnerId);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

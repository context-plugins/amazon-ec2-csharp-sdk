using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayRouteTable
{
    /// <summary>
    /// The ID of the transit gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTableId")]
    public string? TransitGatewayRouteTableId { get; init; }

    /// <summary>
    /// The ID of the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The state of the transit gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateTransitGatewayRouteTable? State { get; init; }

    /// <summary>
    /// Indicates whether this is the default association route table for the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultAssociationRouteTable")]
    public bool? DefaultAssociationRouteTable { get; init; }

    /// <summary>
    /// Indicates whether this is the default propagation route table for the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultPropagationRouteTable")]
    public bool? DefaultPropagationRouteTable { get; init; }

    /// <summary>
    /// The creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// Any tags assigned to the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayRouteTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayRouteTableId.ValueEquals(other.TransitGatewayRouteTableId)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && State.ValueEquals(other.State)
            && DefaultAssociationRouteTable.ValueEquals(other.DefaultAssociationRouteTable)
            && DefaultPropagationRouteTable.ValueEquals(other.DefaultPropagationRouteTable)
            && CreationTime.ValueEquals(other.CreationTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayRouteTableId);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(State);
        hash.AddValue(DefaultAssociationRouteTable);
        hash.AddValue(DefaultPropagationRouteTable);
        hash.AddValue(CreationTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

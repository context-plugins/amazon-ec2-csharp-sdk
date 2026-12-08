using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RouteTable
{
    /// <summary>
    /// The associations between the route table and your subnets or gateways.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Associations")]
    public IReadOnlyList<RouteTableAssociation>? Associations { get; init; }

    /// <summary>
    /// Any virtual private gateway (VGW) propagating routes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropagatingVgws")]
    public IReadOnlyList<PropagatingVgw>? PropagatingVgws { get; init; }

    /// <summary>
    /// The ID of the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// The routes in the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Routes")]
    public IReadOnlyList<Route>? Routes { get; init; }

    /// <summary>
    /// Any tags assigned to the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Associations.ValueEquals(other.Associations)
            && PropagatingVgws.ValueEquals(other.PropagatingVgws)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && Routes.ValueEquals(other.Routes)
            && Tags.ValueEquals(other.Tags)
            && VpcId.ValueEquals(other.VpcId)
            && OwnerId.ValueEquals(other.OwnerId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Associations);
        hash.AddValue(PropagatingVgws);
        hash.AddValue(RouteTableId);
        hash.AddValue(Routes);
        hash.AddValue(Tags);
        hash.AddValue(VpcId);
        hash.AddValue(OwnerId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

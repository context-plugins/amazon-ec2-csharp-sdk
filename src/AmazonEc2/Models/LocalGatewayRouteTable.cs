using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LocalGatewayRouteTable
{
    /// <summary>
    /// The ID of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableId")]
    public string? LocalGatewayRouteTableId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the local gateway route table.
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
    /// The Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The state of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The tags assigned to the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The mode of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public Mode? Mode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public StateReason? StateReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LocalGatewayRouteTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocalGatewayRouteTableId.ValueEquals(other.LocalGatewayRouteTableId)
            && LocalGatewayRouteTableArn.ValueEquals(other.LocalGatewayRouteTableArn)
            && LocalGatewayId.ValueEquals(other.LocalGatewayId)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && Mode.ValueEquals(other.Mode)
            && StateReason.ValueEquals(other.StateReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocalGatewayRouteTableId);
        hash.AddValue(LocalGatewayRouteTableArn);
        hash.AddValue(LocalGatewayId);
        hash.AddValue(OutpostArn);
        hash.AddValue(OwnerId);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(Mode);
        hash.AddValue(StateReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

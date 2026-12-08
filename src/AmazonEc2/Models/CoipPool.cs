using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CoipPool
{
    /// <summary>
    /// The ID of the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolId")]
    public string? PoolId { get; init; }

    /// <summary>
    /// The address ranges of the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolCidrs")]
    public IReadOnlyList<string>? PoolCidrs { get; init; }

    /// <summary>
    /// The ID of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableId")]
    public string? LocalGatewayRouteTableId { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ARN of the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolArn")]
    public string? PoolArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoipPool? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PoolId.ValueEquals(other.PoolId)
            && PoolCidrs.ValueEquals(other.PoolCidrs)
            && LocalGatewayRouteTableId.ValueEquals(other.LocalGatewayRouteTableId)
            && Tags.ValueEquals(other.Tags)
            && PoolArn.ValueEquals(other.PoolArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PoolId);
        hash.AddValue(PoolCidrs);
        hash.AddValue(LocalGatewayRouteTableId);
        hash.AddValue(Tags);
        hash.AddValue(PoolArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

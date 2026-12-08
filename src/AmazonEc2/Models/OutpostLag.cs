using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record OutpostLag
{
    /// <summary>
    /// The Amazon Resource Number (ARN) of the Outpost LAG.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The ID of the Outpost LAG owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The current state of the Outpost LAG.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The ID of the Outpost LAG.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostLagId")]
    public string? OutpostLagId { get; init; }

    /// <summary>
    /// The IDs of the local gateway virtual interfaces associated with the Outpost LAG.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceIds")]
    public IReadOnlyList<string>? LocalGatewayVirtualInterfaceIds { get; init; }

    /// <summary>
    /// The service link virtual interface IDs associated with the Outpost LAG.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceLinkVirtualInterfaceIds")]
    public IReadOnlyList<string>? ServiceLinkVirtualInterfaceIds { get; init; }

    /// <summary>
    /// The tags associated with the Outpost LAG.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutpostLag? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutpostArn.ValueEquals(other.OutpostArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && State.ValueEquals(other.State)
            && OutpostLagId.ValueEquals(other.OutpostLagId)
            && LocalGatewayVirtualInterfaceIds.ValueEquals(other.LocalGatewayVirtualInterfaceIds)
            && ServiceLinkVirtualInterfaceIds.ValueEquals(other.ServiceLinkVirtualInterfaceIds)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutpostArn);
        hash.AddValue(OwnerId);
        hash.AddValue(State);
        hash.AddValue(OutpostLagId);
        hash.AddValue(LocalGatewayVirtualInterfaceIds);
        hash.AddValue(ServiceLinkVirtualInterfaceIds);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

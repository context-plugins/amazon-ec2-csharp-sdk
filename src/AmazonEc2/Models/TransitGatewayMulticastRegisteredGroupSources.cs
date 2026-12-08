using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TransitGatewayMulticastRegisteredGroupSources
{
    /// <summary>
    /// The ID of the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayMulticastDomainId")]
    public string? TransitGatewayMulticastDomainId { get; init; }

    /// <summary>
    /// The IDs of the network interfaces members registered with the transit gateway multicast group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegisteredNetworkInterfaceIds")]
    public IReadOnlyList<string>? RegisteredNetworkInterfaceIds { get; init; }

    /// <summary>
    /// The IP address assigned to the transit gateway multicast group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupIpAddress")]
    public string? GroupIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayMulticastRegisteredGroupSources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayMulticastDomainId.ValueEquals(other.TransitGatewayMulticastDomainId)
            && RegisteredNetworkInterfaceIds.ValueEquals(other.RegisteredNetworkInterfaceIds)
            && GroupIpAddress.ValueEquals(other.GroupIpAddress)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayMulticastDomainId);
        hash.AddValue(RegisteredNetworkInterfaceIds);
        hash.AddValue(GroupIpAddress);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

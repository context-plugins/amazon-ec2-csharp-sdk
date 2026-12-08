using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TransitGatewayMulticastDeregisteredGroupSources
{
    /// <summary>
    /// The ID of the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayMulticastDomainId")]
    public string? TransitGatewayMulticastDomainId { get; init; }

    /// <summary>
    /// The network interface IDs of the non-registered members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeregisteredNetworkInterfaceIds")]
    public IReadOnlyList<string>? DeregisteredNetworkInterfaceIds { get; init; }

    /// <summary>
    /// The IP address assigned to the transit gateway multicast group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupIpAddress")]
    public string? GroupIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayMulticastDeregisteredGroupSources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayMulticastDomainId.ValueEquals(other.TransitGatewayMulticastDomainId)
            && DeregisteredNetworkInterfaceIds.ValueEquals(other.DeregisteredNetworkInterfaceIds)
            && GroupIpAddress.ValueEquals(other.GroupIpAddress)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayMulticastDomainId);
        hash.AddValue(DeregisteredNetworkInterfaceIds);
        hash.AddValue(GroupIpAddress);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

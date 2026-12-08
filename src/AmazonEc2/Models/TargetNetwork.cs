using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TargetNetwork
{
    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationId")]
    public string? AssociationId { get; init; }

    /// <summary>
    /// The ID of the VPC in which the target network (subnet) is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the subnet specified as the target network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetNetworkId")]
    public string? TargetNetworkId { get; init; }

    /// <summary>
    /// The ID of the Client VPN endpoint with which the target network is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpnEndpointId")]
    public string? ClientVpnEndpointId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public AssociationStatus? Status { get; init; }

    /// <summary>
    /// The IDs of the security groups applied to the target network association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    /// <summary>
    /// The Availability Zone names for the target network association, if the Client VPN endpoint uses a Transit Gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The Availability Zone IDs for the target network association, if the Client VPN endpoint uses a Transit Gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneIds")]
    public IReadOnlyList<string>? AvailabilityZoneIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TargetNetwork? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociationId.ValueEquals(other.AssociationId)
            && VpcId.ValueEquals(other.VpcId)
            && TargetNetworkId.ValueEquals(other.TargetNetworkId)
            && ClientVpnEndpointId.ValueEquals(other.ClientVpnEndpointId)
            && Status.ValueEquals(other.Status)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && AvailabilityZoneIds.ValueEquals(other.AvailabilityZoneIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssociationId);
        hash.AddValue(VpcId);
        hash.AddValue(TargetNetworkId);
        hash.AddValue(ClientVpnEndpointId);
        hash.AddValue(Status);
        hash.AddValue(SecurityGroups);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(AvailabilityZoneIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

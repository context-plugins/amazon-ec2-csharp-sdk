using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SecondarySubnet
{
    /// <summary>
    /// The ID of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondarySubnetId")]
    public string? SecondarySubnetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondarySubnetArn")]
    public string? SecondarySubnetArn { get; init; }

    /// <summary>
    /// The ID of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryNetworkId")]
    public string? SecondaryNetworkId { get; init; }

    /// <summary>
    /// The type of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryNetworkType")]
    public SecondaryNetworkType? SecondaryNetworkType { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the Availability Zone of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The Availability Zone of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Information about the IPv4 CIDR blocks associated with the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4CidrBlockAssociations")]
    public IReadOnlyList<SecondarySubnetIpv4CidrBlockAssociation>? Ipv4CidrBlockAssociations { get; init; }

    /// <summary>
    /// The state of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateSecondarySubnet? State { get; init; }

    /// <summary>
    /// The reason for the current state of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// The tags assigned to the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecondarySubnet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecondarySubnetId.ValueEquals(other.SecondarySubnetId)
            && SecondarySubnetArn.ValueEquals(other.SecondarySubnetArn)
            && SecondaryNetworkId.ValueEquals(other.SecondaryNetworkId)
            && SecondaryNetworkType.ValueEquals(other.SecondaryNetworkType)
            && OwnerId.ValueEquals(other.OwnerId)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && Ipv4CidrBlockAssociations.ValueEquals(other.Ipv4CidrBlockAssociations)
            && State.ValueEquals(other.State)
            && StateReason.ValueEquals(other.StateReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecondarySubnetId);
        hash.AddValue(SecondarySubnetArn);
        hash.AddValue(SecondaryNetworkId);
        hash.AddValue(SecondaryNetworkType);
        hash.AddValue(OwnerId);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(Ipv4CidrBlockAssociations);
        hash.AddValue(State);
        hash.AddValue(StateReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

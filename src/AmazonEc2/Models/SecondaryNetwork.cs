using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SecondaryNetwork
{
    /// <summary>
    /// The ID of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryNetworkId")]
    public string? SecondaryNetworkId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryNetworkArn")]
    public string? SecondaryNetworkArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The type of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonElasticComputeCloudSecondaryNetworkApi? Type { get; init; }

    /// <summary>
    /// The state of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudSecondaryNetworkApi? State { get; init; }

    /// <summary>
    /// The reason for the current state of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// Information about the IPv4 CIDR blocks associated with the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4CidrBlockAssociations")]
    public IReadOnlyList<SecondaryNetworkIpv4CidrBlockAssociation>? Ipv4CidrBlockAssociations { get; init; }

    /// <summary>
    /// The tags assigned to the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecondaryNetwork? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecondaryNetworkId.ValueEquals(other.SecondaryNetworkId)
            && SecondaryNetworkArn.ValueEquals(other.SecondaryNetworkArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && Type.ValueEquals(other.Type)
            && State.ValueEquals(other.State)
            && StateReason.ValueEquals(other.StateReason)
            && Ipv4CidrBlockAssociations.ValueEquals(other.Ipv4CidrBlockAssociations)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecondaryNetworkId);
        hash.AddValue(SecondaryNetworkArn);
        hash.AddValue(OwnerId);
        hash.AddValue(Type);
        hash.AddValue(State);
        hash.AddValue(StateReason);
        hash.AddValue(Ipv4CidrBlockAssociations);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

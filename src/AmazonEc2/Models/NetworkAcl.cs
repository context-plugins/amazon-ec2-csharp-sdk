using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record NetworkAcl
{
    /// <summary>
    /// Any associations between the network ACL and your subnets
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Associations")]
    public IReadOnlyList<NetworkAclAssociation>? Associations { get; init; }

    /// <summary>
    /// The entries (rules) in the network ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entries")]
    public IReadOnlyList<NetworkAclEntry>? Entries { get; init; }

    /// <summary>
    /// Indicates whether this is the default network ACL for the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    /// <summary>
    /// The ID of the network ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkAclId")]
    public string? NetworkAclId { get; init; }

    /// <summary>
    /// Any tags assigned to the network ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the VPC for the network ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the network ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkAcl? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Associations.ValueEquals(other.Associations)
            && Entries.ValueEquals(other.Entries)
            && IsDefault.ValueEquals(other.IsDefault)
            && NetworkAclId.ValueEquals(other.NetworkAclId)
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
        hash.AddValue(Entries);
        hash.AddValue(IsDefault);
        hash.AddValue(NetworkAclId);
        hash.AddValue(Tags);
        hash.AddValue(VpcId);
        hash.AddValue(OwnerId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

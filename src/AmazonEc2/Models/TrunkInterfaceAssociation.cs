using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TrunkInterfaceAssociation
{
    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationId")]
    public string? AssociationId { get; init; }

    /// <summary>
    /// The ID of the branch network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BranchInterfaceId")]
    public string? BranchInterfaceId { get; init; }

    /// <summary>
    /// The ID of the trunk network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrunkInterfaceId")]
    public string? TrunkInterfaceId { get; init; }

    /// <summary>
    /// The interface protocol. Valid values are VLAN and GRE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceProtocol")]
    public InterfaceProtocol? InterfaceProtocol { get; init; }

    /// <summary>
    /// The ID of the VLAN when you use the VLAN protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VlanId")]
    public int? VlanId { get; init; }

    /// <summary>
    /// The application key when you use the GRE protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreKey")]
    public int? GreKey { get; init; }

    /// <summary>
    /// The tags for the trunk interface association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrunkInterfaceAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociationId.ValueEquals(other.AssociationId)
            && BranchInterfaceId.ValueEquals(other.BranchInterfaceId)
            && TrunkInterfaceId.ValueEquals(other.TrunkInterfaceId)
            && InterfaceProtocol.ValueEquals(other.InterfaceProtocol)
            && VlanId.ValueEquals(other.VlanId)
            && GreKey.ValueEquals(other.GreKey)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssociationId);
        hash.AddValue(BranchInterfaceId);
        hash.AddValue(TrunkInterfaceId);
        hash.AddValue(InterfaceProtocol);
        hash.AddValue(VlanId);
        hash.AddValue(GreKey);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

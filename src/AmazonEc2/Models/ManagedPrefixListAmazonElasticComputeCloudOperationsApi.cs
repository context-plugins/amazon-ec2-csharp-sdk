using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ManagedPrefixListAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The ID of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListId")]
    public string? PrefixListId { get; init; }

    /// <summary>
    /// The IP address version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressFamily")]
    public string? AddressFamily { get; init; }

    /// <summary>
    /// The current state of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateManagedPrefixList? State { get; init; }

    /// <summary>
    /// The state message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListArn")]
    public string? PrefixListArn { get; init; }

    /// <summary>
    /// The name of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListName")]
    public string? PrefixListName { get; init; }

    /// <summary>
    /// The maximum number of entries for the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxEntries")]
    public int? MaxEntries { get; init; }

    /// <summary>
    /// The version of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public int? Version { get; init; }

    /// <summary>
    /// The tags for the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the owner of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the IPAM prefix list resolver target associated with this managed prefix list. When set, this prefix list becomes an IPAM managed prefix list. An IPAM-managed prefix list is a customer-managed prefix list that has been associated with an IPAM prefix list resolver target. When a prefix list becomes IPAM managed, its CIDRs are automatically synchronized based on the IPAM prefix list resolver's CIDR selection rules, and direct CIDR modifications are restricted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverTargetId")]
    public string? IpamPrefixListResolverTargetId { get; init; }

    /// <summary>
    /// Indicates whether synchronization with an IPAM prefix list resolver is enabled for this managed prefix list. When enabled, the prefix list CIDRs are automatically updated based on the resolver's CIDR selection rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverSyncEnabled")]
    public bool? IpamPrefixListResolverSyncEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedPrefixListAmazonElasticComputeCloudOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrefixListId.ValueEquals(other.PrefixListId)
            && AddressFamily.ValueEquals(other.AddressFamily)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && PrefixListArn.ValueEquals(other.PrefixListArn)
            && PrefixListName.ValueEquals(other.PrefixListName)
            && MaxEntries.ValueEquals(other.MaxEntries)
            && Version.ValueEquals(other.Version)
            && Tags.ValueEquals(other.Tags)
            && OwnerId.ValueEquals(other.OwnerId)
            && IpamPrefixListResolverTargetId.ValueEquals(other.IpamPrefixListResolverTargetId)
            && IpamPrefixListResolverSyncEnabled.ValueEquals(other.IpamPrefixListResolverSyncEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrefixListId);
        hash.AddValue(AddressFamily);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(PrefixListArn);
        hash.AddValue(PrefixListName);
        hash.AddValue(MaxEntries);
        hash.AddValue(Version);
        hash.AddValue(Tags);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamPrefixListResolverTargetId);
        hash.AddValue(IpamPrefixListResolverSyncEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

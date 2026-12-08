using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyManagedPrefixListRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyManagedPrefixList";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the prefix list.
    /// </summary>
    [JsonPropertyName("PrefixListId")]
    public required string PrefixListId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current version of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public int? CurrentVersion { get; init; }

    /// <summary>
    /// A name for the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListName")]
    public string? PrefixListName { get; init; }

    /// <summary>
    /// One or more entries to add to the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddEntries")]
    public IReadOnlyList<AddPrefixListEntry>? AddEntries { get; init; }

    /// <summary>
    /// One or more entries to remove from the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveEntries")]
    public IReadOnlyList<RemovePrefixListEntry>? RemoveEntries { get; init; }

    /// <summary>
    /// The maximum number of entries for the prefix list. You cannot modify the entries of a prefix list and modify the size of a prefix list at the same time. If any of the resources that reference the prefix list cannot support the new maximum size, the modify operation fails. Check the state message for the IDs of the first ten resources that do not support the new maximum size.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxEntries")]
    public int? MaxEntries { get; init; }

    /// <summary>
    /// Indicates whether synchronization with an IPAM prefix list resolver should be enabled for this managed prefix list. When enabled, the prefix list CIDRs are automatically updated based on the associated resolver's CIDR selection rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverSyncEnabled")]
    public bool? IpamPrefixListResolverSyncEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyManagedPrefixListRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && PrefixListId.ValueEquals(other.PrefixListId)
            && CurrentVersion.ValueEquals(other.CurrentVersion)
            && PrefixListName.ValueEquals(other.PrefixListName)
            && AddEntries.ValueEquals(other.AddEntries)
            && RemoveEntries.ValueEquals(other.RemoveEntries)
            && MaxEntries.ValueEquals(other.MaxEntries)
            && IpamPrefixListResolverSyncEnabled.ValueEquals(other.IpamPrefixListResolverSyncEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(PrefixListId);
        hash.AddValue(CurrentVersion);
        hash.AddValue(PrefixListName);
        hash.AddValue(AddEntries);
        hash.AddValue(RemoveEntries);
        hash.AddValue(MaxEntries);
        hash.AddValue(IpamPrefixListResolverSyncEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

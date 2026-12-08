using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamPrefixListResolverTarget
{
    /// <summary>
    /// The ID of the IPAM prefix list resolver target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverTargetId")]
    public string? IpamPrefixListResolverTargetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IPAM prefix list resolver target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverTargetArn")]
    public string? IpamPrefixListResolverTargetArn { get; init; }

    /// <summary>
    /// The ID of the IPAM prefix list resolver associated with this target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverId")]
    public string? IpamPrefixListResolverId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the IPAM prefix list resolver target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the managed prefix list associated with this target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListId")]
    public string? PrefixListId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the prefix list associated with this target is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListRegion")]
    public string? PrefixListRegion { get; init; }

    /// <summary>
    /// The desired version of the prefix list that this target should synchronize with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredVersion")]
    public int? DesiredVersion { get; init; }

    /// <summary>
    /// The version of the prefix list that was last successfully synchronized by this target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSyncedVersion")]
    public int? LastSyncedVersion { get; init; }

    /// <summary>
    /// Indicates whether this target automatically tracks the latest version of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrackLatestVersion")]
    public bool? TrackLatestVersion { get; init; }

    /// <summary>
    /// A message describing the current state of the IPAM prefix list resolver target, including any error information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// The current state of the IPAM prefix list resolver target. Valid values include create-in-progress, create-complete, create-failed, modify-in-progress, modify-complete, modify-failed, delete-in-progress, delete-complete, and delete-failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi? State { get; init; }

    /// <summary>
    /// The tags assigned to the IPAM prefix list resolver target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamPrefixListResolverTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpamPrefixListResolverTargetId.ValueEquals(other.IpamPrefixListResolverTargetId)
            && IpamPrefixListResolverTargetArn.ValueEquals(other.IpamPrefixListResolverTargetArn)
            && IpamPrefixListResolverId.ValueEquals(other.IpamPrefixListResolverId)
            && OwnerId.ValueEquals(other.OwnerId)
            && PrefixListId.ValueEquals(other.PrefixListId)
            && PrefixListRegion.ValueEquals(other.PrefixListRegion)
            && DesiredVersion.ValueEquals(other.DesiredVersion)
            && LastSyncedVersion.ValueEquals(other.LastSyncedVersion)
            && TrackLatestVersion.ValueEquals(other.TrackLatestVersion)
            && StateMessage.ValueEquals(other.StateMessage)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpamPrefixListResolverTargetId);
        hash.AddValue(IpamPrefixListResolverTargetArn);
        hash.AddValue(IpamPrefixListResolverId);
        hash.AddValue(OwnerId);
        hash.AddValue(PrefixListId);
        hash.AddValue(PrefixListRegion);
        hash.AddValue(DesiredVersion);
        hash.AddValue(LastSyncedVersion);
        hash.AddValue(TrackLatestVersion);
        hash.AddValue(StateMessage);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

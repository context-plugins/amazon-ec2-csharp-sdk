using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamResourceDiscovery
{
    /// <summary>
    /// The ID of the owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The resource discovery ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryId")]
    public string? IpamResourceDiscoveryId { get; init; }

    /// <summary>
    /// The resource discovery Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryArn")]
    public string? IpamResourceDiscoveryArn { get; init; }

    /// <summary>
    /// The resource discovery Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryRegion")]
    public string? IpamResourceDiscoveryRegion { get; init; }

    /// <summary>
    /// The resource discovery description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The operating Regions for the resource discovery. Operating Regions are Amazon Web Services Regions where the IPAM is allowed to manage IP address CIDRs. IPAM only discovers and monitors resources in the Amazon Web Services Regions you select as operating Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingRegions")]
    public IReadOnlyList<IpamOperatingRegion>? OperatingRegions { get; init; }

    /// <summary>
    /// Defines if the resource discovery is the default. The default resource discovery is the resource discovery automatically created when you create an IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    /// <summary>
    /// The lifecycle state of the resource discovery. create-in-progress - Resource discovery is being created. create-complete - Resource discovery creation is complete. create-failed - Resource discovery creation has failed. modify-in-progress - Resource discovery is being modified. modify-complete - Resource discovery modification is complete. modify-failed - Resource discovery modification has failed. delete-in-progress - Resource discovery is being deleted. delete-complete - Resource discovery deletion is complete. delete-failed - Resource discovery deletion has failed. isolate-in-progress - Ama
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateIpamResourceDiscovery? State { get; init; }

    /// <summary>
    /// A tag is a label that you assign to an Amazon Web Services resource. Each tag consists of a key and an optional value. You can use tags to search and filter your resources or track your Amazon Web Services costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// If your IPAM is integrated with Amazon Web Services Organizations and you add an organizational unit (OU) exclusion, IPAM will not manage the IP addresses in accounts in that OU exclusion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitExclusions")]
    public IReadOnlyList<IpamOrganizationalUnitExclusion>? OrganizationalUnitExclusions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamResourceDiscovery? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamResourceDiscoveryId.ValueEquals(other.IpamResourceDiscoveryId)
            && IpamResourceDiscoveryArn.ValueEquals(other.IpamResourceDiscoveryArn)
            && IpamResourceDiscoveryRegion.ValueEquals(other.IpamResourceDiscoveryRegion)
            && Description.ValueEquals(other.Description)
            && OperatingRegions.ValueEquals(other.OperatingRegions)
            && IsDefault.ValueEquals(other.IsDefault)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && OrganizationalUnitExclusions.ValueEquals(other.OrganizationalUnitExclusions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamResourceDiscoveryId);
        hash.AddValue(IpamResourceDiscoveryArn);
        hash.AddValue(IpamResourceDiscoveryRegion);
        hash.AddValue(Description);
        hash.AddValue(OperatingRegions);
        hash.AddValue(IsDefault);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(OrganizationalUnitExclusions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

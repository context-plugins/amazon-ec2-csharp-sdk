using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyIpamResourceDiscoveryRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyIpamResourceDiscovery";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// A resource discovery ID.
    /// </summary>
    [JsonPropertyName("IpamResourceDiscoveryId")]
    public required string IpamResourceDiscoveryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A resource discovery description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Add operating Regions to the resource discovery. Operating Regions are Amazon Web Services Regions where the IPAM is allowed to manage IP address CIDRs. IPAM only discovers and monitors resources in the Amazon Web Services Regions you select as operating Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddOperatingRegions")]
    public IReadOnlyList<AddIpamOperatingRegion>? AddOperatingRegions { get; init; }

    /// <summary>
    /// Remove operating Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveOperatingRegions")]
    public IReadOnlyList<RemoveIpamOperatingRegion>? RemoveOperatingRegions { get; init; }

    /// <summary>
    /// Add an Organizational Unit (OU) exclusion to your IPAM. If your IPAM is integrated with Amazon Web Services Organizations and you add an organizational unit (OU) exclusion, IPAM will not manage the IP addresses in accounts in that OU exclusion. There is a limit on the number of exclusions you can create. For more information, see Quotas for your IPAM in the Amazon VPC IPAM User Guide. The resulting set of exclusions must not result in "overlap", meaning two or more OU exclusions must not exclude the same OU. For more information and examples, see the Amazon Web Services CLI request process in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddOrganizationalUnitExclusions")]
    public IReadOnlyList<AddIpamOrganizationalUnitExclusion>? AddOrganizationalUnitExclusions { get; init; }

    /// <summary>
    /// Remove an Organizational Unit (OU) exclusion to your IPAM. If your IPAM is integrated with Amazon Web Services Organizations and you add an organizational unit (OU) exclusion, IPAM will not manage the IP addresses in accounts in that OU exclusion. There is a limit on the number of exclusions you can create. For more information, see Quotas for your IPAM in the Amazon VPC IPAM User Guide. The resulting set of exclusions must not result in "overlap", meaning two or more OU exclusions must not exclude the same OU. For more information and examples, see the Amazon Web Services CLI request process
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveOrganizationalUnitExclusions")]
    public IReadOnlyList<RemoveIpamOrganizationalUnitExclusion>? RemoveOrganizationalUnitExclusions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyIpamResourceDiscoveryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && IpamResourceDiscoveryId.ValueEquals(other.IpamResourceDiscoveryId)
            && Description.ValueEquals(other.Description)
            && AddOperatingRegions.ValueEquals(other.AddOperatingRegions)
            && RemoveOperatingRegions.ValueEquals(other.RemoveOperatingRegions)
            && AddOrganizationalUnitExclusions.ValueEquals(other.AddOrganizationalUnitExclusions)
            && RemoveOrganizationalUnitExclusions.ValueEquals(other.RemoveOrganizationalUnitExclusions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(IpamResourceDiscoveryId);
        hash.AddValue(Description);
        hash.AddValue(AddOperatingRegions);
        hash.AddValue(RemoveOperatingRegions);
        hash.AddValue(AddOrganizationalUnitExclusions);
        hash.AddValue(RemoveOrganizationalUnitExclusions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

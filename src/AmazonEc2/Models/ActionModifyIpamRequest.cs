using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyIpamRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyIpam";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the IPAM you want to modify.
    /// </summary>
    [JsonPropertyName("IpamId")]
    public required string IpamId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the IPAM you want to modify.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Choose the operating Regions for the IPAM. Operating Regions are Amazon Web Services Regions where the IPAM is allowed to manage IP address CIDRs. IPAM only discovers and monitors resources in the Amazon Web Services Regions you select as operating Regions. For more information about operating Regions, see Create an IPAM in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddOperatingRegions")]
    public IReadOnlyList<AddIpamOperatingRegion>? AddOperatingRegions { get; init; }

    /// <summary>
    /// The operating Regions to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveOperatingRegions")]
    public IReadOnlyList<RemoveIpamOperatingRegion>? RemoveOperatingRegions { get; init; }

    /// <summary>
    /// IPAM is offered in a Free Tier and an Advanced Tier. For more information about the features available in each tier and the costs associated with the tiers, see Amazon VPC pricing &gt; IPAM tab.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tier")]
    public Tier? Tier { get; init; }

    /// <summary>
    /// Enable this option to use your own GUA ranges as private IPv6 addresses. This option is disabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnablePrivateGua")]
    public bool? EnablePrivateGua { get; init; }

    /// <summary>
    /// A metered account is an Amazon Web Services account that is charged for active IP addresses managed in IPAM. For more information, see Enable cost distribution in the Amazon VPC IPAM User Guide. Possible values: ipam-owner (default): The Amazon Web Services account which owns the IPAM is charged for all active IP addresses managed in IPAM. resource-owner: The Amazon Web Services account that owns the IP address is charged for the active IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MeteredAccount")]
    public MeteredAccount? MeteredAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyIpamRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && IpamId.ValueEquals(other.IpamId)
            && Description.ValueEquals(other.Description)
            && AddOperatingRegions.ValueEquals(other.AddOperatingRegions)
            && RemoveOperatingRegions.ValueEquals(other.RemoveOperatingRegions)
            && Tier.ValueEquals(other.Tier)
            && EnablePrivateGua.ValueEquals(other.EnablePrivateGua)
            && MeteredAccount.ValueEquals(other.MeteredAccount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(IpamId);
        hash.AddValue(Description);
        hash.AddValue(AddOperatingRegions);
        hash.AddValue(RemoveOperatingRegions);
        hash.AddValue(Tier);
        hash.AddValue(EnablePrivateGua);
        hash.AddValue(MeteredAccount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

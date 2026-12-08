using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Ipam
{
    /// <summary>
    /// The Amazon Web Services account ID of the owner of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamId")]
    public string? IpamId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamArn")]
    public string? IpamArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRegion")]
    public string? IpamRegion { get; init; }

    /// <summary>
    /// The ID of the IPAM's default public scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDefaultScopeId")]
    public string? PublicDefaultScopeId { get; init; }

    /// <summary>
    /// The ID of the IPAM's default private scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDefaultScopeId")]
    public string? PrivateDefaultScopeId { get; init; }

    /// <summary>
    /// The number of scopes in the IPAM. The scope quota is 5. For more information on quotas, see Quotas in IPAM in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScopeCount")]
    public int? ScopeCount { get; init; }

    /// <summary>
    /// The description for the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The operating Regions for an IPAM. Operating Regions are Amazon Web Services Regions where the IPAM is allowed to manage IP address CIDRs. IPAM only discovers and monitors resources in the Amazon Web Services Regions you select as operating Regions. For more information about operating Regions, see Create an IPAM in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingRegions")]
    public IReadOnlyList<IpamOperatingRegion>? OperatingRegions { get; init; }

    /// <summary>
    /// The state of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamApi? State { get; init; }

    /// <summary>
    /// The key/value combination of a tag assigned to the resource. Use the tag key in the filter name and the tag value as the filter value. For example, to find all resources that have a tag with the key Owner and the value TeamA, specify tag:Owner for the filter name and TeamA for the filter value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The IPAM's default resource discovery ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultResourceDiscoveryId")]
    public string? DefaultResourceDiscoveryId { get; init; }

    /// <summary>
    /// The IPAM's default resource discovery association ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultResourceDiscoveryAssociationId")]
    public string? DefaultResourceDiscoveryAssociationId { get; init; }

    /// <summary>
    /// The IPAM's resource discovery association count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDiscoveryAssociationCount")]
    public int? ResourceDiscoveryAssociationCount { get; init; }

    /// <summary>
    /// The state message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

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

    public virtual bool Equals(Ipam? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamId.ValueEquals(other.IpamId)
            && IpamArn.ValueEquals(other.IpamArn)
            && IpamRegion.ValueEquals(other.IpamRegion)
            && PublicDefaultScopeId.ValueEquals(other.PublicDefaultScopeId)
            && PrivateDefaultScopeId.ValueEquals(other.PrivateDefaultScopeId)
            && ScopeCount.ValueEquals(other.ScopeCount)
            && Description.ValueEquals(other.Description)
            && OperatingRegions.ValueEquals(other.OperatingRegions)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && DefaultResourceDiscoveryId.ValueEquals(other.DefaultResourceDiscoveryId)
            && DefaultResourceDiscoveryAssociationId.ValueEquals(other.DefaultResourceDiscoveryAssociationId)
            && ResourceDiscoveryAssociationCount.ValueEquals(other.ResourceDiscoveryAssociationCount)
            && StateMessage.ValueEquals(other.StateMessage)
            && Tier.ValueEquals(other.Tier)
            && EnablePrivateGua.ValueEquals(other.EnablePrivateGua)
            && MeteredAccount.ValueEquals(other.MeteredAccount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamId);
        hash.AddValue(IpamArn);
        hash.AddValue(IpamRegion);
        hash.AddValue(PublicDefaultScopeId);
        hash.AddValue(PrivateDefaultScopeId);
        hash.AddValue(ScopeCount);
        hash.AddValue(Description);
        hash.AddValue(OperatingRegions);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(DefaultResourceDiscoveryId);
        hash.AddValue(DefaultResourceDiscoveryAssociationId);
        hash.AddValue(ResourceDiscoveryAssociationCount);
        hash.AddValue(StateMessage);
        hash.AddValue(Tier);
        hash.AddValue(EnablePrivateGua);
        hash.AddValue(MeteredAccount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

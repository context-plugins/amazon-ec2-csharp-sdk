using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamPool
{
    /// <summary>
    /// The Amazon Web Services account ID of the owner of the IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPoolId")]
    public string? IpamPoolId { get; init; }

    /// <summary>
    /// The ID of the source IPAM pool. You can use this option to create an IPAM pool within an existing source pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIpamPoolId")]
    public string? SourceIpamPoolId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPoolArn")]
    public string? IpamPoolArn { get; init; }

    /// <summary>
    /// The ARN of the scope of the IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamScopeArn")]
    public string? IpamScopeArn { get; init; }

    /// <summary>
    /// In IPAM, a scope is the highest-level container within IPAM. An IPAM contains two default scopes. Each scope represents the IP space for a single network. The private scope is intended for all private IP address space. The public scope is intended for all public IP address space. Scopes enable you to reuse IP addresses across multiple unconnected networks without causing IP address overlap or conflict.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamScopeType")]
    public IpamScopeType? IpamScopeType { get; init; }

    /// <summary>
    /// The ARN of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamArn")]
    public string? IpamArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region of the IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRegion")]
    public string? IpamRegion { get; init; }

    /// <summary>
    /// The locale of the IPAM pool. The locale for the pool should be one of the following: An Amazon Web Services Region where you want this IPAM pool to be available for allocations. The network border group for an Amazon Web Services Local Zone where you want this IPAM pool to be available for allocations (supported Local Zones). This option is only available for IPAM IPv4 pools in the public scope. If you choose an Amazon Web Services Region for locale that has not been configured as an operating Region for the IPAM, you'll get an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Locale")]
    public string? Locale { get; init; }

    /// <summary>
    /// The depth of pools in your IPAM pool. The pool depth quota is 10. For more information, see Quotas in IPAM in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolDepth")]
    public int? PoolDepth { get; init; }

    /// <summary>
    /// The state of the IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamPoolApi? State { get; init; }

    /// <summary>
    /// The state message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// The description of the IPAM pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// If selected, IPAM will continuously look for resources within the CIDR range of this pool and automatically import them as allocations into your IPAM. The CIDRs that will be allocated for these resources must not already be allocated to other resources in order for the import to succeed. IPAM will import a CIDR regardless of its compliance with the pool's allocation rules, so a resource might be imported and subsequently marked as noncompliant. If IPAM discovers multiple CIDRs that overlap, IPAM will import the largest CIDR only. If IPAM discovers multiple CIDRs with matching CIDRs, IPAM will
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoImport")]
    public bool? AutoImport { get; init; }

    /// <summary>
    /// Determines if a pool is publicly advertisable. This option is not available for pools with AddressFamily set to ipv4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PubliclyAdvertisable")]
    public bool? PubliclyAdvertisable { get; init; }

    /// <summary>
    /// The address family of the pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressFamily")]
    public AddressFamilyIpamPool? AddressFamily { get; init; }

    /// <summary>
    /// The minimum netmask length required for CIDR allocations in this IPAM pool to be compliant. The minimum netmask length must be less than the maximum netmask length. Possible netmask lengths for IPv4 addresses are 0 - 32. Possible netmask lengths for IPv6 addresses are 0 - 128.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationMinNetmaskLength")]
    public int? AllocationMinNetmaskLength { get; init; }

    /// <summary>
    /// The maximum netmask length possible for CIDR allocations in this IPAM pool to be compliant. The maximum netmask length must be greater than the minimum netmask length. Possible netmask lengths for IPv4 addresses are 0 - 32. Possible netmask lengths for IPv6 addresses are 0 - 128.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationMaxNetmaskLength")]
    public int? AllocationMaxNetmaskLength { get; init; }

    /// <summary>
    /// The default netmask length for allocations added to this pool. If, for example, the CIDR assigned to this pool is 10.0.0.0/8 and you enter 16 here, new allocations will default to 10.0.0.0/16.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationDefaultNetmaskLength")]
    public int? AllocationDefaultNetmaskLength { get; init; }

    /// <summary>
    /// Tags that are required for resources that use CIDRs from this IPAM pool. Resources that do not have these tags will not be allowed to allocate space from the pool. If the resources have their tags changed after they have allocated space or if the allocation tagging requirements are changed on the pool, the resource may be marked as noncompliant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationResourceTags")]
    public IReadOnlyList<IpamResourceTag>? AllocationResourceTags { get; init; }

    /// <summary>
    /// The key/value combination of a tag assigned to the resource. Use the tag key in the filter name and the tag value as the filter value. For example, to find all resources that have a tag with the key Owner and the value TeamA, specify tag:Owner for the filter name and TeamA for the filter value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Limits which service in Amazon Web Services that the pool can be used in. "ec2", for example, allows users to use space for Elastic IP addresses and VPCs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsService")]
    public AwsService? AwsService { get; init; }

    /// <summary>
    /// The IP address source for pools in the public scope. Only used for provisioning IP address CIDRs to pools in the public scope. Default is BYOIP. For more information, see Create IPv6 pools in the Amazon VPC IPAM User Guide. By default, you can add only one Amazon-provided IPv6 CIDR block to a top-level IPv6 pool. For information on increasing the default limit, see Quotas for your IPAM in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpSource")]
    public PublicIpSourceIpamPool? PublicIpSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceResource")]
    public IpamPoolSourceResource? SourceResource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamPool? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamPoolId.ValueEquals(other.IpamPoolId)
            && SourceIpamPoolId.ValueEquals(other.SourceIpamPoolId)
            && IpamPoolArn.ValueEquals(other.IpamPoolArn)
            && IpamScopeArn.ValueEquals(other.IpamScopeArn)
            && IpamScopeType.ValueEquals(other.IpamScopeType)
            && IpamArn.ValueEquals(other.IpamArn)
            && IpamRegion.ValueEquals(other.IpamRegion)
            && Locale.ValueEquals(other.Locale)
            && PoolDepth.ValueEquals(other.PoolDepth)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && Description.ValueEquals(other.Description)
            && AutoImport.ValueEquals(other.AutoImport)
            && PubliclyAdvertisable.ValueEquals(other.PubliclyAdvertisable)
            && AddressFamily.ValueEquals(other.AddressFamily)
            && AllocationMinNetmaskLength.ValueEquals(other.AllocationMinNetmaskLength)
            && AllocationMaxNetmaskLength.ValueEquals(other.AllocationMaxNetmaskLength)
            && AllocationDefaultNetmaskLength.ValueEquals(other.AllocationDefaultNetmaskLength)
            && AllocationResourceTags.ValueEquals(other.AllocationResourceTags)
            && Tags.ValueEquals(other.Tags)
            && AwsService.ValueEquals(other.AwsService)
            && PublicIpSource.ValueEquals(other.PublicIpSource)
            && SourceResource.ValueEquals(other.SourceResource)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamPoolId);
        hash.AddValue(SourceIpamPoolId);
        hash.AddValue(IpamPoolArn);
        hash.AddValue(IpamScopeArn);
        hash.AddValue(IpamScopeType);
        hash.AddValue(IpamArn);
        hash.AddValue(IpamRegion);
        hash.AddValue(Locale);
        hash.AddValue(PoolDepth);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(Description);
        hash.AddValue(AutoImport);
        hash.AddValue(PubliclyAdvertisable);
        hash.AddValue(AddressFamily);
        hash.AddValue(AllocationMinNetmaskLength);
        hash.AddValue(AllocationMaxNetmaskLength);
        hash.AddValue(AllocationDefaultNetmaskLength);
        hash.AddValue(AllocationResourceTags);
        hash.AddValue(Tags);
        hash.AddValue(AwsService);
        hash.AddValue(PublicIpSource);
        hash.AddValue(SourceResource);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

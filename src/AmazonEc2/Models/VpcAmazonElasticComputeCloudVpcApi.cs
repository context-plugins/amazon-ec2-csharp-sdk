using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpcAmazonElasticComputeCloudVpcApi
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The allowed tenancy of instances launched into the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTenancy")]
    public InstanceTenancyVpc? InstanceTenancy { get; init; }

    /// <summary>
    /// Information about the IPv6 CIDR blocks associated with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlockAssociationSet")]
    public IReadOnlyList<VpcIpv6CidrBlockAssociation>? Ipv6CidrBlockAssociationSet { get; init; }

    /// <summary>
    /// Information about the IPv4 CIDR blocks associated with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlockAssociationSet")]
    public IReadOnlyList<VpcCidrBlockAssociation>? CidrBlockAssociationSet { get; init; }

    /// <summary>
    /// Indicates whether the VPC is the default VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionControl")]
    public VpcEncryptionControl? EncryptionControl { get; init; }

    /// <summary>
    /// Any tags assigned to the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockPublicAccessStates")]
    public BlockPublicAccessStates? BlockPublicAccessStates { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The current state of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVpc? State { get; init; }

    /// <summary>
    /// The primary IPv4 CIDR block for the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The ID of the set of DHCP options you've associated with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DhcpOptionsId")]
    public string? DhcpOptionsId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcAmazonElasticComputeCloudVpcApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && InstanceTenancy.ValueEquals(other.InstanceTenancy)
            && Ipv6CidrBlockAssociationSet.ValueEquals(other.Ipv6CidrBlockAssociationSet)
            && CidrBlockAssociationSet.ValueEquals(other.CidrBlockAssociationSet)
            && IsDefault.ValueEquals(other.IsDefault)
            && EncryptionControl.ValueEquals(other.EncryptionControl)
            && Tags.ValueEquals(other.Tags)
            && BlockPublicAccessStates.ValueEquals(other.BlockPublicAccessStates)
            && VpcId.ValueEquals(other.VpcId)
            && State.ValueEquals(other.State)
            && CidrBlock.ValueEquals(other.CidrBlock)
            && DhcpOptionsId.ValueEquals(other.DhcpOptionsId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(InstanceTenancy);
        hash.AddValue(Ipv6CidrBlockAssociationSet);
        hash.AddValue(CidrBlockAssociationSet);
        hash.AddValue(IsDefault);
        hash.AddValue(EncryptionControl);
        hash.AddValue(Tags);
        hash.AddValue(BlockPublicAccessStates);
        hash.AddValue(VpcId);
        hash.AddValue(State);
        hash.AddValue(CidrBlock);
        hash.AddValue(DhcpOptionsId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

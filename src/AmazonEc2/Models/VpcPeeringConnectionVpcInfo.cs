using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VpcPeeringConnectionVpcInfo
{
    /// <summary>
    /// The IPv4 CIDR block for the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The IPv6 CIDR block for the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlockSet")]
    public IReadOnlyList<Ipv6CidrBlock>? Ipv6CidrBlockSet { get; init; }

    /// <summary>
    /// Information about the IPv4 CIDR blocks for the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlockSet")]
    public IReadOnlyList<CidrBlock>? CidrBlockSet { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeeringOptions")]
    public VpcPeeringConnectionOptionsDescription? PeeringOptions { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The Region in which the VPC is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Region")]
    public string? Region { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcPeeringConnectionVpcInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CidrBlock.ValueEquals(other.CidrBlock)
            && Ipv6CidrBlockSet.ValueEquals(other.Ipv6CidrBlockSet)
            && CidrBlockSet.ValueEquals(other.CidrBlockSet)
            && OwnerId.ValueEquals(other.OwnerId)
            && PeeringOptions.ValueEquals(other.PeeringOptions)
            && VpcId.ValueEquals(other.VpcId)
            && Region.ValueEquals(other.Region)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CidrBlock);
        hash.AddValue(Ipv6CidrBlockSet);
        hash.AddValue(CidrBlockSet);
        hash.AddValue(OwnerId);
        hash.AddValue(PeeringOptions);
        hash.AddValue(VpcId);
        hash.AddValue(Region);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayRequestOptions
{
    /// <summary>
    /// A private Autonomous System Number (ASN) for the Amazon side of a BGP session. The range is 64512 to 65534 for 16-bit ASNs and 4200000000 to 4294967294 for 32-bit ASNs. The default is 64512.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonSideAsn")]
    public int? AmazonSideAsn { get; init; }

    /// <summary>
    /// Enable or disable automatic acceptance of attachment requests. Disabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAcceptSharedAttachments")]
    public AutoAcceptSharedAttachments? AutoAcceptSharedAttachments { get; init; }

    /// <summary>
    /// Enable or disable automatic association with the default association route table. Enabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultRouteTableAssociation")]
    public DefaultRouteTableAssociation? DefaultRouteTableAssociation { get; init; }

    /// <summary>
    /// Enable or disable automatic propagation of routes to the default propagation route table. Enabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultRouteTablePropagation")]
    public DefaultRouteTablePropagation? DefaultRouteTablePropagation { get; init; }

    /// <summary>
    /// Enable or disable Equal Cost Multipath Protocol support. Enabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnEcmpSupport")]
    public VpnEcmpSupport? VpnEcmpSupport { get; init; }

    /// <summary>
    /// Enable or disable DNS support. Enabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsSupport")]
    public DnsSupport? DnsSupport { get; init; }

    /// <summary>
    /// Enables you to reference a security group across VPCs attached to a transit gateway to simplify security group management. This option is disabled by default. For more information about security group referencing, see Security group referencing in the Amazon Web Services Transit Gateways Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupReferencingSupport")]
    public SecurityGroupReferencingSupport? SecurityGroupReferencingSupport { get; init; }

    /// <summary>
    /// Indicates whether multicast is enabled on the transit gateway
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MulticastSupport")]
    public MulticastSupport? MulticastSupport { get; init; }

    /// <summary>
    /// One or more IPv4 or IPv6 CIDR blocks for the transit gateway. Must be a size /24 CIDR block or larger for IPv4, or a size /64 CIDR block or larger for IPv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayCidrBlocks")]
    public IReadOnlyList<string>? TransitGatewayCidrBlocks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayRequestOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AmazonSideAsn.ValueEquals(other.AmazonSideAsn)
            && AutoAcceptSharedAttachments.ValueEquals(other.AutoAcceptSharedAttachments)
            && DefaultRouteTableAssociation.ValueEquals(other.DefaultRouteTableAssociation)
            && DefaultRouteTablePropagation.ValueEquals(other.DefaultRouteTablePropagation)
            && VpnEcmpSupport.ValueEquals(other.VpnEcmpSupport)
            && DnsSupport.ValueEquals(other.DnsSupport)
            && SecurityGroupReferencingSupport.ValueEquals(other.SecurityGroupReferencingSupport)
            && MulticastSupport.ValueEquals(other.MulticastSupport)
            && TransitGatewayCidrBlocks.ValueEquals(other.TransitGatewayCidrBlocks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AmazonSideAsn);
        hash.AddValue(AutoAcceptSharedAttachments);
        hash.AddValue(DefaultRouteTableAssociation);
        hash.AddValue(DefaultRouteTablePropagation);
        hash.AddValue(VpnEcmpSupport);
        hash.AddValue(DnsSupport);
        hash.AddValue(SecurityGroupReferencingSupport);
        hash.AddValue(MulticastSupport);
        hash.AddValue(TransitGatewayCidrBlocks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

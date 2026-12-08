using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayOptions
{
    /// <summary>
    /// A private Autonomous System Number (ASN) for the Amazon side of a BGP session. The range is 64512 to 65534 for 16-bit ASNs and 4200000000 to 4294967294 for 32-bit ASNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonSideAsn")]
    public int? AmazonSideAsn { get; init; }

    /// <summary>
    /// The transit gateway CIDR blocks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayCidrBlocks")]
    public IReadOnlyList<string>? TransitGatewayCidrBlocks { get; init; }

    /// <summary>
    /// Indicates whether attachment requests are automatically accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAcceptSharedAttachments")]
    public AutoAcceptSharedAttachmentsTransitGatewayOptions? AutoAcceptSharedAttachments { get; init; }

    /// <summary>
    /// Indicates whether resource attachments are automatically associated with the default association route table. Enabled by default. Either defaultRouteTableAssociation or defaultRouteTablePropagation must be set to enable for Amazon Web Services Transit Gateway to create the default transit gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultRouteTableAssociation")]
    public DefaultRouteTableAssociationTransitGatewayOptions? DefaultRouteTableAssociation { get; init; }

    /// <summary>
    /// The ID of the default association route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationDefaultRouteTableId")]
    public string? AssociationDefaultRouteTableId { get; init; }

    /// <summary>
    /// Indicates whether resource attachments automatically propagate routes to the default propagation route table. Enabled by default. If defaultRouteTablePropagation is set to enable, Amazon Web Services Transit Gateway creates the default transit gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultRouteTablePropagation")]
    public DefaultRouteTablePropagationTransitGatewayOptions? DefaultRouteTablePropagation { get; init; }

    /// <summary>
    /// The ID of the default propagation route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropagationDefaultRouteTableId")]
    public string? PropagationDefaultRouteTableId { get; init; }

    /// <summary>
    /// Indicates whether Equal Cost Multipath Protocol support is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnEcmpSupport")]
    public VpnEcmpSupportTransitGatewayOptions? VpnEcmpSupport { get; init; }

    /// <summary>
    /// Indicates whether DNS support is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsSupport")]
    public DnsSupportTransitGatewayOptions? DnsSupport { get; init; }

    /// <summary>
    /// Enables you to reference a security group across VPCs attached to a transit gateway to simplify security group management. This option is disabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupReferencingSupport")]
    public SecurityGroupReferencingSupportTransitGatewayOptions? SecurityGroupReferencingSupport { get; init; }

    /// <summary>
    /// Indicates whether multicast is enabled on the transit gateway
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MulticastSupport")]
    public MulticastSupport? MulticastSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionSupport")]
    public EncryptionSupportAmazonElasticComputeCloudTransitGatewayApi? EncryptionSupport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AmazonSideAsn.ValueEquals(other.AmazonSideAsn)
            && TransitGatewayCidrBlocks.ValueEquals(other.TransitGatewayCidrBlocks)
            && AutoAcceptSharedAttachments.ValueEquals(other.AutoAcceptSharedAttachments)
            && DefaultRouteTableAssociation.ValueEquals(other.DefaultRouteTableAssociation)
            && AssociationDefaultRouteTableId.ValueEquals(other.AssociationDefaultRouteTableId)
            && DefaultRouteTablePropagation.ValueEquals(other.DefaultRouteTablePropagation)
            && PropagationDefaultRouteTableId.ValueEquals(other.PropagationDefaultRouteTableId)
            && VpnEcmpSupport.ValueEquals(other.VpnEcmpSupport)
            && DnsSupport.ValueEquals(other.DnsSupport)
            && SecurityGroupReferencingSupport.ValueEquals(other.SecurityGroupReferencingSupport)
            && MulticastSupport.ValueEquals(other.MulticastSupport)
            && EncryptionSupport.ValueEquals(other.EncryptionSupport)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AmazonSideAsn);
        hash.AddValue(TransitGatewayCidrBlocks);
        hash.AddValue(AutoAcceptSharedAttachments);
        hash.AddValue(DefaultRouteTableAssociation);
        hash.AddValue(AssociationDefaultRouteTableId);
        hash.AddValue(DefaultRouteTablePropagation);
        hash.AddValue(PropagationDefaultRouteTableId);
        hash.AddValue(VpnEcmpSupport);
        hash.AddValue(DnsSupport);
        hash.AddValue(SecurityGroupReferencingSupport);
        hash.AddValue(MulticastSupport);
        hash.AddValue(EncryptionSupport);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

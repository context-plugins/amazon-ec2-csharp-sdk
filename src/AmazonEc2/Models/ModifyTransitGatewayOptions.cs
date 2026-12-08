using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ModifyTransitGatewayOptions
{
    /// <summary>
    /// Adds IPv4 or IPv6 CIDR blocks for the transit gateway. Must be a size /24 CIDR block or larger for IPv4, or a size /64 CIDR block or larger for IPv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddTransitGatewayCidrBlocks")]
    public IReadOnlyList<string>? AddTransitGatewayCidrBlocks { get; init; }

    /// <summary>
    /// Removes CIDR blocks for the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveTransitGatewayCidrBlocks")]
    public IReadOnlyList<string>? RemoveTransitGatewayCidrBlocks { get; init; }

    /// <summary>
    /// Enable or disable Equal Cost Multipath Protocol support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnEcmpSupport")]
    public VpnEcmpSupportModifyTransitGatewayOptions? VpnEcmpSupport { get; init; }

    /// <summary>
    /// Enable or disable DNS support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsSupport")]
    public DnsSupportModifyTransitGatewayOptions? DnsSupport { get; init; }

    /// <summary>
    /// Enables you to reference a security group across VPCs attached to a transit gateway to simplify security group management. This option is disabled by default. For more information about security group referencing, see Security group referencing in the Amazon Web Services Transit Gateways Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupReferencingSupport")]
    public SecurityGroupReferencingSupport? SecurityGroupReferencingSupport { get; init; }

    /// <summary>
    /// Enable or disable automatic acceptance of attachment requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAcceptSharedAttachments")]
    public AutoAcceptSharedAttachmentsModifyTransitGatewayOptions? AutoAcceptSharedAttachments { get; init; }

    /// <summary>
    /// Enable or disable automatic association with the default association route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultRouteTableAssociation")]
    public DefaultRouteTableAssociationModifyTransitGatewayOptions? DefaultRouteTableAssociation { get; init; }

    /// <summary>
    /// The ID of the default association route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationDefaultRouteTableId")]
    public string? AssociationDefaultRouteTableId { get; init; }

    /// <summary>
    /// Indicates whether resource attachments automatically propagate routes to the default propagation route table. Enabled by default. If defaultRouteTablePropagation is set to enable, Amazon Web Services Transit Gateway will create the default transit gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultRouteTablePropagation")]
    public DefaultRouteTablePropagationModifyTransitGatewayOptions? DefaultRouteTablePropagation { get; init; }

    /// <summary>
    /// The ID of the default propagation route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropagationDefaultRouteTableId")]
    public string? PropagationDefaultRouteTableId { get; init; }

    /// <summary>
    /// A private Autonomous System Number (ASN) for the Amazon side of a BGP session. The range is 64512 to 65534 for 16-bit ASNs and 4200000000 to 4294967294 for 32-bit ASNs. The modify ASN operation is not allowed on a transit gateway if it has the following attachments: Dynamic VPN Static VPN Direct Connect Gateway Connect VPN Concentrator Client VPN You must first delete all transit gateway attachments configured prior to modifying the ASN on the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonSideAsn")]
    public int? AmazonSideAsn { get; init; }

    /// <summary>
    /// Enable or disable encryption support for VPC Encryption Control.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionSupport")]
    public EncryptionSupportModifyTransitGatewayOptions? EncryptionSupport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyTransitGatewayOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddTransitGatewayCidrBlocks.ValueEquals(other.AddTransitGatewayCidrBlocks)
            && RemoveTransitGatewayCidrBlocks.ValueEquals(other.RemoveTransitGatewayCidrBlocks)
            && VpnEcmpSupport.ValueEquals(other.VpnEcmpSupport)
            && DnsSupport.ValueEquals(other.DnsSupport)
            && SecurityGroupReferencingSupport.ValueEquals(other.SecurityGroupReferencingSupport)
            && AutoAcceptSharedAttachments.ValueEquals(other.AutoAcceptSharedAttachments)
            && DefaultRouteTableAssociation.ValueEquals(other.DefaultRouteTableAssociation)
            && AssociationDefaultRouteTableId.ValueEquals(other.AssociationDefaultRouteTableId)
            && DefaultRouteTablePropagation.ValueEquals(other.DefaultRouteTablePropagation)
            && PropagationDefaultRouteTableId.ValueEquals(other.PropagationDefaultRouteTableId)
            && AmazonSideAsn.ValueEquals(other.AmazonSideAsn)
            && EncryptionSupport.ValueEquals(other.EncryptionSupport)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddTransitGatewayCidrBlocks);
        hash.AddValue(RemoveTransitGatewayCidrBlocks);
        hash.AddValue(VpnEcmpSupport);
        hash.AddValue(DnsSupport);
        hash.AddValue(SecurityGroupReferencingSupport);
        hash.AddValue(AutoAcceptSharedAttachments);
        hash.AddValue(DefaultRouteTableAssociation);
        hash.AddValue(AssociationDefaultRouteTableId);
        hash.AddValue(DefaultRouteTablePropagation);
        hash.AddValue(PropagationDefaultRouteTableId);
        hash.AddValue(AmazonSideAsn);
        hash.AddValue(EncryptionSupport);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

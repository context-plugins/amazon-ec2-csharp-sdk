using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ModifyTransitGatewayAttachmentNatConfigurationResult
{
    /// <summary>
    /// The ID of the transit gateway attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public string? TransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The state of NAT gateway support for the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewaySupport")]
    public NatGatewaySupportVariantNycemj? NatGatewaySupport { get; init; }

    /// <summary>
    /// Specifies whether the transit gateway installs routes for the NAT CIDRs in the route tables to which the attachment propagates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatSystemRouteSupport")]
    public NatSystemRouteSupport? NatSystemRouteSupport { get; init; }

    /// <summary>
    /// The NAT gateway rules for the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayRules")]
    public IReadOnlyList<TransitGatewayNatRule>? NatGatewayRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyTransitGatewayAttachmentNatConfigurationResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayAttachmentId.ValueEquals(other.TransitGatewayAttachmentId)
            && NatGatewaySupport.ValueEquals(other.NatGatewaySupport)
            && NatSystemRouteSupport.ValueEquals(other.NatSystemRouteSupport)
            && NatGatewayRules.ValueEquals(other.NatGatewayRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayAttachmentId);
        hash.AddValue(NatGatewaySupport);
        hash.AddValue(NatSystemRouteSupport);
        hash.AddValue(NatGatewayRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

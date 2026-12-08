using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayMulticastDomainAssociations
{
    /// <summary>
    /// The ID of the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayMulticastDomainId")]
    public string? TransitGatewayMulticastDomainId { get; init; }

    /// <summary>
    /// The ID of the transit gateway attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public string? TransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The ID of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The type of resource, for example a VPC attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public ResourceTypeTransitGatewayMulticastGroup? ResourceType { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceOwnerId")]
    public string? ResourceOwnerId { get; init; }

    /// <summary>
    /// The subnets associated with the multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<SubnetAssociation>? Subnets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayMulticastDomainAssociations? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayMulticastDomainId.ValueEquals(other.TransitGatewayMulticastDomainId)
            && TransitGatewayAttachmentId.ValueEquals(other.TransitGatewayAttachmentId)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceOwnerId.ValueEquals(other.ResourceOwnerId)
            && Subnets.ValueEquals(other.Subnets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayMulticastDomainId);
        hash.AddValue(TransitGatewayAttachmentId);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceOwnerId);
        hash.AddValue(Subnets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

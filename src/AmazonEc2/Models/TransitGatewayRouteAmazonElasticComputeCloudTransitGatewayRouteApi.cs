using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayRouteAmazonElasticComputeCloudTransitGatewayRouteApi
{
    /// <summary>
    /// The CIDR block used for destination matches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidrBlock")]
    public string? DestinationCidrBlock { get; init; }

    /// <summary>
    /// The ID of the prefix list used for destination matches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListId")]
    public string? PrefixListId { get; init; }

    /// <summary>
    /// The ID of the transit gateway route table announcement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayRouteTableAnnouncementId")]
    public string? TransitGatewayRouteTableAnnouncementId { get; init; }

    /// <summary>
    /// The attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAttachments")]
    public IReadOnlyList<TransitGatewayRouteAttachment>? TransitGatewayAttachments { get; init; }

    /// <summary>
    /// The route type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeTransitGatewayRoute? Type { get; init; }

    /// <summary>
    /// The state of the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudLocalGatewayRouteApi? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayRouteAmazonElasticComputeCloudTransitGatewayRouteApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationCidrBlock.ValueEquals(other.DestinationCidrBlock)
            && PrefixListId.ValueEquals(other.PrefixListId)
            && TransitGatewayRouteTableAnnouncementId.ValueEquals(other.TransitGatewayRouteTableAnnouncementId)
            && TransitGatewayAttachments.ValueEquals(other.TransitGatewayAttachments)
            && Type.ValueEquals(other.Type)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationCidrBlock);
        hash.AddValue(PrefixListId);
        hash.AddValue(TransitGatewayRouteTableAnnouncementId);
        hash.AddValue(TransitGatewayAttachments);
        hash.AddValue(Type);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

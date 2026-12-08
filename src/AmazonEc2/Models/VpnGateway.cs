using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpnGateway
{
    /// <summary>
    /// The private Autonomous System Number (ASN) for the Amazon side of a BGP session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonSideAsn")]
    public int? AmazonSideAsn { get; init; }

    /// <summary>
    /// Any tags assigned to the virtual private gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the virtual private gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpnGatewayId")]
    public string? VpnGatewayId { get; init; }

    /// <summary>
    /// The current state of the virtual private gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVpnGateway? State { get; init; }

    /// <summary>
    /// The type of VPN connection the virtual private gateway supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonElasticComputeCloudVpnGatewayApi? Type { get; init; }

    /// <summary>
    /// The Availability Zone where the virtual private gateway was created, if applicable. This field may be empty or not returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Any VPCs attached to the virtual private gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcAttachments")]
    public IReadOnlyList<VpcAttachment>? VpcAttachments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpnGateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AmazonSideAsn.ValueEquals(other.AmazonSideAsn)
            && Tags.ValueEquals(other.Tags)
            && VpnGatewayId.ValueEquals(other.VpnGatewayId)
            && State.ValueEquals(other.State)
            && Type.ValueEquals(other.Type)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && VpcAttachments.ValueEquals(other.VpcAttachments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AmazonSideAsn);
        hash.AddValue(Tags);
        hash.AddValue(VpnGatewayId);
        hash.AddValue(State);
        hash.AddValue(Type);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(VpcAttachments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

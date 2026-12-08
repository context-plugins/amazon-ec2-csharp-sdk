using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayPeeringAttachment
{
    /// <summary>
    /// The ID of the transit gateway peering attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public string? TransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The ID of the accepter transit gateway attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccepterTransitGatewayAttachmentId")]
    public string? AccepterTransitGatewayAttachmentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterTgwInfo")]
    public PeeringTgwInfo? RequesterTgwInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccepterTgwInfo")]
    public PeeringTgwInfo? AccepterTgwInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public TransitGatewayPeeringAttachmentOptions? Options { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public PeeringAttachmentStatus? Status { get; init; }

    /// <summary>
    /// The state of the transit gateway peering attachment. Note that the initiating state has been deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudTransitGatewayPeeringAttachmentApi? State { get; init; }

    /// <summary>
    /// The time the transit gateway peering attachment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The tags for the transit gateway peering attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayPeeringAttachment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayAttachmentId.ValueEquals(other.TransitGatewayAttachmentId)
            && AccepterTransitGatewayAttachmentId.ValueEquals(other.AccepterTransitGatewayAttachmentId)
            && RequesterTgwInfo.ValueEquals(other.RequesterTgwInfo)
            && AccepterTgwInfo.ValueEquals(other.AccepterTgwInfo)
            && Options.ValueEquals(other.Options)
            && Status.ValueEquals(other.Status)
            && State.ValueEquals(other.State)
            && CreationTime.ValueEquals(other.CreationTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayAttachmentId);
        hash.AddValue(AccepterTransitGatewayAttachmentId);
        hash.AddValue(RequesterTgwInfo);
        hash.AddValue(AccepterTgwInfo);
        hash.AddValue(Options);
        hash.AddValue(Status);
        hash.AddValue(State);
        hash.AddValue(CreationTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

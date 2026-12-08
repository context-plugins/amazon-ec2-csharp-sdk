using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayVpcAttachment
{
    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public string? TransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The ID of the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayId")]
    public string? TransitGatewayId { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcOwnerId")]
    public string? VpcOwnerId { get; init; }

    /// <summary>
    /// The state of the VPC attachment. Note that the initiating state has been deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudTransitGatewayVpcAttachmentApi? State { get; init; }

    /// <summary>
    /// The IDs of the subnets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public TransitGatewayVpcAttachmentOptions? Options { get; init; }

    /// <summary>
    /// The tags for the VPC attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransitGatewayVpcAttachment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransitGatewayAttachmentId.ValueEquals(other.TransitGatewayAttachmentId)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && VpcId.ValueEquals(other.VpcId)
            && VpcOwnerId.ValueEquals(other.VpcOwnerId)
            && State.ValueEquals(other.State)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && CreationTime.ValueEquals(other.CreationTime)
            && Options.ValueEquals(other.Options)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransitGatewayAttachmentId);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(VpcId);
        hash.AddValue(VpcOwnerId);
        hash.AddValue(State);
        hash.AddValue(SubnetIds);
        hash.AddValue(CreationTime);
        hash.AddValue(Options);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

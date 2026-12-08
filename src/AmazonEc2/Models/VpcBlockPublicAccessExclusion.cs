using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VpcBlockPublicAccessExclusion
{
    /// <summary>
    /// The ID of the exclusion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionId")]
    public string? ExclusionId { get; init; }

    /// <summary>
    /// The exclusion mode for internet gateway traffic. allow-bidirectional: Allow all internet traffic to and from the excluded VPCs and subnets. allow-egress: Allow outbound internet traffic from the excluded VPCs and subnets. Block inbound internet traffic to the excluded VPCs and subnets. Only applies when VPC Block Public Access is set to Bidirectional.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetGatewayExclusionMode")]
    public InternetGatewayExclusionMode? InternetGatewayExclusionMode { get; init; }

    /// <summary>
    /// The ARN of the exclusion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The state of the exclusion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi? State { get; init; }

    /// <summary>
    /// The reason for the current exclusion state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// When the exclusion was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTimestamp")]
    public DateTimeOffset? CreationTimestamp { get; init; }

    /// <summary>
    /// When the exclusion was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTimestamp")]
    public DateTimeOffset? LastUpdateTimestamp { get; init; }

    /// <summary>
    /// When the exclusion was deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionTimestamp")]
    public DateTimeOffset? DeletionTimestamp { get; init; }

    /// <summary>
    /// tag - The key/value combination of a tag assigned to the resource. Use the tag key in the filter name and the tag value as the filter value. For example, to find all resources that have a tag with the key Owner and the value TeamA, specify tag:Owner for the filter name and TeamA for the filter value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcBlockPublicAccessExclusion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExclusionId.ValueEquals(other.ExclusionId)
            && InternetGatewayExclusionMode.ValueEquals(other.InternetGatewayExclusionMode)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && State.ValueEquals(other.State)
            && Reason.ValueEquals(other.Reason)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && LastUpdateTimestamp.ValueEquals(other.LastUpdateTimestamp)
            && DeletionTimestamp.ValueEquals(other.DeletionTimestamp)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExclusionId);
        hash.AddValue(InternetGatewayExclusionMode);
        hash.AddValue(ResourceArn);
        hash.AddValue(State);
        hash.AddValue(Reason);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(LastUpdateTimestamp);
        hash.AddValue(DeletionTimestamp);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

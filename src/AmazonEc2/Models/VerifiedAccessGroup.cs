using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessGroup
{
    /// <summary>
    /// The ID of the Verified Access group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessGroupId")]
    public string? VerifiedAccessGroupId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services Verified Access instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessInstanceId")]
    public string? VerifiedAccessInstanceId { get; init; }

    /// <summary>
    /// A description for the Amazon Web Services Verified Access group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Web Services account number that owns the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Owner")]
    public string? Owner { get; init; }

    /// <summary>
    /// The ARN of the Verified Access group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessGroupArn")]
    public string? VerifiedAccessGroupArn { get; init; }

    /// <summary>
    /// The creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public string? CreationTime { get; init; }

    /// <summary>
    /// The last updated time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    /// <summary>
    /// The deletion time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionTime")]
    public string? DeletionTime { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SseSpecification")]
    public VerifiedAccessSseSpecificationResponse? SseSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VerifiedAccessGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VerifiedAccessGroupId.ValueEquals(other.VerifiedAccessGroupId)
            && VerifiedAccessInstanceId.ValueEquals(other.VerifiedAccessInstanceId)
            && Description.ValueEquals(other.Description)
            && Owner.ValueEquals(other.Owner)
            && VerifiedAccessGroupArn.ValueEquals(other.VerifiedAccessGroupArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && DeletionTime.ValueEquals(other.DeletionTime)
            && Tags.ValueEquals(other.Tags)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VerifiedAccessGroupId);
        hash.AddValue(VerifiedAccessInstanceId);
        hash.AddValue(Description);
        hash.AddValue(Owner);
        hash.AddValue(VerifiedAccessGroupArn);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(DeletionTime);
        hash.AddValue(Tags);
        hash.AddValue(SseSpecification);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

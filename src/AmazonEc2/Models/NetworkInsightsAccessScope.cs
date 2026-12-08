using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record NetworkInsightsAccessScope
{
    /// <summary>
    /// The ID of the Network Access Scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeId")]
    public string? NetworkInsightsAccessScopeId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Network Access Scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInsightsAccessScopeArn")]
    public string? NetworkInsightsAccessScopeArn { get; init; }

    /// <summary>
    /// The creation date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDate")]
    public DateTimeOffset? CreatedDate { get; init; }

    /// <summary>
    /// The last updated date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedDate")]
    public DateTimeOffset? UpdatedDate { get; init; }

    /// <summary>
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInsightsAccessScope? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkInsightsAccessScopeId.ValueEquals(other.NetworkInsightsAccessScopeId)
            && NetworkInsightsAccessScopeArn.ValueEquals(other.NetworkInsightsAccessScopeArn)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && UpdatedDate.ValueEquals(other.UpdatedDate)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkInsightsAccessScopeId);
        hash.AddValue(NetworkInsightsAccessScopeArn);
        hash.AddValue(CreatedDate);
        hash.AddValue(UpdatedDate);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

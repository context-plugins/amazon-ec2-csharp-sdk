using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessInstance
{
    /// <summary>
    /// The ID of the Amazon Web Services Verified Access instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessInstanceId")]
    public string? VerifiedAccessInstanceId { get; init; }

    /// <summary>
    /// A description for the Amazon Web Services Verified Access instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The IDs of the Amazon Web Services Verified Access trust providers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessTrustProviders")]
    public IReadOnlyList<VerifiedAccessTrustProviderCondensed>? VerifiedAccessTrustProviders { get; init; }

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
    /// The tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Indicates whether support for Federal Information Processing Standards (FIPS) is enabled on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FipsEnabled")]
    public bool? FipsEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrEndpointsCustomSubDomain")]
    public VerifiedAccessInstanceCustomSubDomain? CidrEndpointsCustomSubDomain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VerifiedAccessInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VerifiedAccessInstanceId.ValueEquals(other.VerifiedAccessInstanceId)
            && Description.ValueEquals(other.Description)
            && VerifiedAccessTrustProviders.ValueEquals(other.VerifiedAccessTrustProviders)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && Tags.ValueEquals(other.Tags)
            && FipsEnabled.ValueEquals(other.FipsEnabled)
            && CidrEndpointsCustomSubDomain.ValueEquals(other.CidrEndpointsCustomSubDomain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VerifiedAccessInstanceId);
        hash.AddValue(Description);
        hash.AddValue(VerifiedAccessTrustProviders);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(Tags);
        hash.AddValue(FipsEnabled);
        hash.AddValue(CidrEndpointsCustomSubDomain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

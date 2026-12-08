using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VerifiedAccessTrustProvider
{
    /// <summary>
    /// The ID of the Amazon Web Services Verified Access trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessTrustProviderId")]
    public string? VerifiedAccessTrustProviderId { get; init; }

    /// <summary>
    /// A description for the Amazon Web Services Verified Access trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of Verified Access trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustProviderType")]
    public TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessTrustProviderApi? TrustProviderType { get; init; }

    /// <summary>
    /// The type of user-based trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserTrustProviderType")]
    public UserTrustProviderType? UserTrustProviderType { get; init; }

    /// <summary>
    /// The type of device-based trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceTrustProviderType")]
    public DeviceTrustProviderType? DeviceTrustProviderType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OidcOptions")]
    public OidcOptions? OidcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceOptions")]
    public DeviceOptions? DeviceOptions { get; init; }

    /// <summary>
    /// The identifier to be used when working with policy rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyReferenceName")]
    public string? PolicyReferenceName { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SseSpecification")]
    public VerifiedAccessSseSpecificationResponse? SseSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NativeApplicationOidcOptions")]
    public NativeApplicationOidcOptions? NativeApplicationOidcOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VerifiedAccessTrustProvider? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VerifiedAccessTrustProviderId.ValueEquals(other.VerifiedAccessTrustProviderId)
            && Description.ValueEquals(other.Description)
            && TrustProviderType.ValueEquals(other.TrustProviderType)
            && UserTrustProviderType.ValueEquals(other.UserTrustProviderType)
            && DeviceTrustProviderType.ValueEquals(other.DeviceTrustProviderType)
            && OidcOptions.ValueEquals(other.OidcOptions)
            && DeviceOptions.ValueEquals(other.DeviceOptions)
            && PolicyReferenceName.ValueEquals(other.PolicyReferenceName)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && Tags.ValueEquals(other.Tags)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && NativeApplicationOidcOptions.ValueEquals(other.NativeApplicationOidcOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VerifiedAccessTrustProviderId);
        hash.AddValue(Description);
        hash.AddValue(TrustProviderType);
        hash.AddValue(UserTrustProviderType);
        hash.AddValue(DeviceTrustProviderType);
        hash.AddValue(OidcOptions);
        hash.AddValue(DeviceOptions);
        hash.AddValue(PolicyReferenceName);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(Tags);
        hash.AddValue(SseSpecification);
        hash.AddValue(NativeApplicationOidcOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

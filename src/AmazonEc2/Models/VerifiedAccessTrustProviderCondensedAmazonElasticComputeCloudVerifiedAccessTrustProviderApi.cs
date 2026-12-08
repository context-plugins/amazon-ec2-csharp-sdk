using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VerifiedAccessTrustProviderCondensedAmazonElasticComputeCloudVerifiedAccessTrustProviderApi
{
    /// <summary>
    /// The ID of the trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessTrustProviderId")]
    public string? VerifiedAccessTrustProviderId { get; init; }

    /// <summary>
    /// The description of trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of trust provider (user- or device-based).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustProviderType")]
    public TrustProviderTypeVerifiedAccessTrustProviderCondensed? TrustProviderType { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceMetadataDefaultsResponse
{
    /// <summary>
    /// Indicates whether IMDSv2 is required. optional – IMDSv2 is optional, which means that you can use either IMDSv2 or IMDSv1. required – IMDSv2 is required, which means that IMDSv1 is disabled, and you must use IMDSv2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpTokens")]
    public HttpTokensAmazonElasticComputeCloudOperationsApi? HttpTokens { get; init; }

    /// <summary>
    /// The maximum number of hops that the metadata token can travel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpPutResponseHopLimit")]
    public int? HttpPutResponseHopLimit { get; init; }

    /// <summary>
    /// Indicates whether the IMDS endpoint for an instance is enabled or disabled. When disabled, the instance metadata can't be accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpEndpoint")]
    public HttpEndpointAmazonElasticComputeCloudOperationsApi? HttpEndpoint { get; init; }

    /// <summary>
    /// Indicates whether access to instance tags from the instance metadata is enabled or disabled. For more information, see View tags for your EC2 instances using instance metadata in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMetadataTags")]
    public InstanceMetadataTagsAmazonElasticComputeCloudOperationsApi? InstanceMetadataTags { get; init; }

    /// <summary>
    /// The entity that manages the IMDS default settings. Possible values include: account - The IMDS default settings are managed by the account. declarative-policy - The IMDS default settings are managed by a declarative policy and can't be modified by the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedBy")]
    public ManagedByInstanceMetadataDefaultsResponse? ManagedBy { get; init; }

    /// <summary>
    /// The customized exception message that is specified in the declarative policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedExceptionMessage")]
    public string? ManagedExceptionMessage { get; init; }

    /// <summary>
    /// Indicates whether to enforce the requirement of IMDSv2 on an instance at the time of launch. When enforcement is enabled, the instance can't launch unless IMDSv2 (HttpTokens) is set to required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpTokensEnforced")]
    public HttpTokensEnforced? HttpTokensEnforced { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

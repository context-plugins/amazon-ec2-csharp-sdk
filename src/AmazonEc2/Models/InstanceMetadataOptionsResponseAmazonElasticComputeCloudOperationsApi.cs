using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceMetadataOptionsResponseAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The state of the metadata option changes. pending - The metadata options are being updated and the instance is not ready to process metadata traffic with the new selection. applied - The metadata options have been successfully applied on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StatePending? State { get; init; }

    /// <summary>
    /// Indicates whether IMDSv2 is required. optional - IMDSv2 is optional, which means that you can use either IMDSv2 or IMDSv1. required - IMDSv2 is required, which means that IMDSv1 is disabled, and you must use IMDSv2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpTokens")]
    public HttpTokensInstanceMetadataOptionsResponse? HttpTokens { get; init; }

    /// <summary>
    /// The maximum number of hops that the metadata token can travel. Possible values: Integers from 1 to 64
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpPutResponseHopLimit")]
    public int? HttpPutResponseHopLimit { get; init; }

    /// <summary>
    /// Indicates whether the HTTP metadata endpoint on your instances is enabled or disabled. If the value is disabled, you cannot access your instance metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpEndpoint")]
    public HttpEndpointInstanceMetadataOptionsResponse? HttpEndpoint { get; init; }

    /// <summary>
    /// Indicates whether the IPv6 endpoint for the instance metadata service is enabled or disabled. Default: disabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpProtocolIpv6")]
    public HttpProtocolIpv6InstanceMetadataOptionsResponse? HttpProtocolIpv6 { get; init; }

    /// <summary>
    /// Indicates whether access to instance tags from the instance metadata is enabled or disabled. For more information, see View tags for your EC2 instances using instance metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMetadataTags")]
    public InstanceMetadataTagsInstanceMetadataOptionsResponse? InstanceMetadataTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

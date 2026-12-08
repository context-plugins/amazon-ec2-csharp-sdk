using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceMetadataOptionsRequest
{
    /// <summary>
    /// Indicates whether IMDSv2 is required. optional - IMDSv2 is optional, which means that you can use either IMDSv2 or IMDSv1. required - IMDSv2 is required, which means that IMDSv1 is disabled, and you must use IMDSv2. Default: If the value of ImdsSupport for the Amazon Machine Image (AMI) for your instance is v2.0 and the account level default is set to no-preference, the default is required. If the value of ImdsSupport for the Amazon Machine Image (AMI) for your instance is v2.0, but the account level default is set to V1 or V2, the default is optional. The default value can also be affected by
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpTokens")]
    public HttpTokensInstanceMetadataOptionsRequest? HttpTokens { get; init; }

    /// <summary>
    /// The maximum number of hops that the metadata token can travel. Possible values: Integers from 1 to 64
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpPutResponseHopLimit")]
    public int? HttpPutResponseHopLimit { get; init; }

    /// <summary>
    /// Enables or disables the HTTP metadata endpoint on your instances. If you specify a value of disabled, you cannot access your instance metadata. Default: enabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpEndpoint")]
    public HttpEndpointInstanceMetadataOptionsRequest? HttpEndpoint { get; init; }

    /// <summary>
    /// Enables or disables the IPv6 endpoint for the instance metadata service. Default: disabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpProtocolIpv6")]
    public HttpProtocolIpv6InstanceMetadataOptionsRequest? HttpProtocolIpv6 { get; init; }

    /// <summary>
    /// Set to enabled to allow access to instance tags from the instance metadata. Set to disabled to turn off access to instance tags from the instance metadata. For more information, see View tags for your EC2 instances using instance metadata. Default: disabled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMetadataTags")]
    public InstanceMetadataTagsInstanceMetadataOptionsRequest? InstanceMetadataTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VpcPeeringConnectionOptionsDescription
{
    /// <summary>
    /// Indicates whether a local VPC can resolve public DNS hostnames to private IP addresses when queried from instances in a peer VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowDnsResolutionFromRemoteVpc")]
    public bool? AllowDnsResolutionFromRemoteVpc { get; init; }

    /// <summary>
    /// Deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowEgressFromLocalClassicLinkToRemoteVpc")]
    public bool? AllowEgressFromLocalClassicLinkToRemoteVpc { get; init; }

    /// <summary>
    /// Deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowEgressFromLocalVpcToRemoteClassicLink")]
    public bool? AllowEgressFromLocalVpcToRemoteClassicLink { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

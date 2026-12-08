using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayVpcAttachmentOptions
{
    /// <summary>
    /// Indicates whether DNS support is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsSupport")]
    public DnsSupportTransitGatewayOptions? DnsSupport { get; init; }

    /// <summary>
    /// Enables you to reference a security group across VPCs attached to a transit gateway to simplify security group management. This option is enabled by default. For more information about security group referencing, see Security group referencing in the Amazon Web Services Transit Gateways Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupReferencingSupport")]
    public SecurityGroupReferencingSupportAmazonElasticComputeCloudTransitGatewayVpcAttachmentApi? SecurityGroupReferencingSupport { get; init; }

    /// <summary>
    /// Indicates whether IPv6 support is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Support")]
    public Ipv6Support? Ipv6Support { get; init; }

    /// <summary>
    /// Indicates whether appliance mode support is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplianceModeSupport")]
    public ApplianceModeSupport? ApplianceModeSupport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

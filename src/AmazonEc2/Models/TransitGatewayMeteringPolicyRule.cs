using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayMeteringPolicyRule
{
    /// <summary>
    /// The ID of the source transit gateway attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTransitGatewayAttachmentId")]
    public string? SourceTransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The type of the source transit gateway attachment. Note that the tgw-peering resource type has been deprecated. To configure metering policies for Connect, use the transport attachment type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTransitGatewayAttachmentType")]
    public SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule? SourceTransitGatewayAttachmentType { get; init; }

    /// <summary>
    /// The source CIDR block for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCidrBlock")]
    public string? SourceCidrBlock { get; init; }

    /// <summary>
    /// The source port range for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePortRange")]
    public string? SourcePortRange { get; init; }

    /// <summary>
    /// The ID of the destination transit gateway attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTransitGatewayAttachmentId")]
    public string? DestinationTransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The type of the destination transit gateway attachment. Note that the tgw-peering resource type has been deprecated. To configure metering policies for Connect, use the transport attachment type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTransitGatewayAttachmentType")]
    public DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule? DestinationTransitGatewayAttachmentType { get; init; }

    /// <summary>
    /// The destination CIDR block for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidrBlock")]
    public string? DestinationCidrBlock { get; init; }

    /// <summary>
    /// The destination port range for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPortRange")]
    public string? DestinationPortRange { get; init; }

    /// <summary>
    /// The protocol for the rule (1, 6, 17, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

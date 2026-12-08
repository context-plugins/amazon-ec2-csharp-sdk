using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateTransitGatewayMeteringPolicyEntryRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateTransitGatewayMeteringPolicyEntry";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway metering policy to add the entry to.
    /// </summary>
    [JsonPropertyName("TransitGatewayMeteringPolicyId")]
    public required string TransitGatewayMeteringPolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rule number for the metering policy entry. Rules are processed in order from lowest to highest number.
    /// </summary>
    [JsonPropertyName("PolicyRuleNumber")]
    public required int PolicyRuleNumber { get; init; }

    /// <summary>
    /// The ID of the source transit gateway attachment for traffic matching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTransitGatewayAttachmentId")]
    public string? SourceTransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The type of the source transit gateway attachment for traffic matching. Note that the tgw-peering resource type has been deprecated. To configure metering policies for Connect, use the transport attachment type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTransitGatewayAttachmentType")]
    public SourceTransitGatewayAttachmentType? SourceTransitGatewayAttachmentType { get; init; }

    /// <summary>
    /// The source CIDR block for traffic matching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCidrBlock")]
    public string? SourceCidrBlock { get; init; }

    /// <summary>
    /// The source port range for traffic matching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePortRange")]
    public string? SourcePortRange { get; init; }

    /// <summary>
    /// The ID of the destination transit gateway attachment for traffic matching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTransitGatewayAttachmentId")]
    public string? DestinationTransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// The type of the destination transit gateway attachment for traffic matching. Note that the tgw-peering resource type has been deprecated. To configure metering policies for Connect, use the transport attachment type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTransitGatewayAttachmentType")]
    public DestinationTransitGatewayAttachmentType? DestinationTransitGatewayAttachmentType { get; init; }

    /// <summary>
    /// The destination CIDR block for traffic matching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidrBlock")]
    public string? DestinationCidrBlock { get; init; }

    /// <summary>
    /// The destination port range for traffic matching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPortRange")]
    public string? DestinationPortRange { get; init; }

    /// <summary>
    /// The protocol for traffic matching (1, 6, 17, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID to which the metered traffic should be attributed.
    /// </summary>
    [JsonPropertyName("MeteredAccount")]
    public required MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi MeteredAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

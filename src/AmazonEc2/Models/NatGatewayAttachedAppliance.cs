using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NatGatewayAttachedAppliance
{
    /// <summary>
    /// The type of appliance attached to the NAT Gateway. For network firewall proxy functionality, this will be "network-firewall-proxy".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonElasticComputeCloudNatGatewayApi? Type { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the attached appliance, identifying the specific proxy or security appliance resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplianceArn")]
    public string? ApplianceArn { get; init; }

    /// <summary>
    /// The VPC endpoint ID used to route traffic from application VPCs to the proxy for inspection and filtering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// The current attachment state of the appliance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentState")]
    public AttachmentState? AttachmentState { get; init; }

    /// <summary>
    /// The current modification state of the appliance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModificationState")]
    public ModificationState? ModificationState { get; init; }

    /// <summary>
    /// The failure code if the appliance attachment or modification operation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureCode")]
    public string? FailureCode { get; init; }

    /// <summary>
    /// A descriptive message explaining the failure if the appliance attachment or modification operation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureMessage")]
    public string? FailureMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

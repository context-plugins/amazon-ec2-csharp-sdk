using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayPolicyTableEntry
{
    /// <summary>
    /// The rule number for the transit gateway policy table entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyRuleNumber")]
    public string? PolicyRuleNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyRule")]
    public TransitGatewayPolicyRule? PolicyRule { get; init; }

    /// <summary>
    /// The ID of the target route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetRouteTableId")]
    public string? TargetRouteTableId { get; init; }

    /// <summary>
    /// The state of the transit gateway policy table entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudTransitGatewayPolicyTableEntryApi? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

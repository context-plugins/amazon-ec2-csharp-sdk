using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateTransitGatewayPolicyTableEntryRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateTransitGatewayPolicyTableEntry";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway policy table.
    /// </summary>
    [JsonPropertyName("TransitGatewayPolicyTableId")]
    public required string TransitGatewayPolicyTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rule number for the policy table entry. Lower rule numbers are evaluated first and take precedence.
    /// </summary>
    [JsonPropertyName("PolicyRuleNumber")]
    public required string PolicyRuleNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyRule")]
    public TransitGatewayRequestPolicyRule? PolicyRule { get; init; }

    /// <summary>
    /// The ID of the transit gateway route table to use for traffic matching this rule.
    /// </summary>
    [JsonPropertyName("TargetRouteTableId")]
    public required string TargetRouteTableId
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

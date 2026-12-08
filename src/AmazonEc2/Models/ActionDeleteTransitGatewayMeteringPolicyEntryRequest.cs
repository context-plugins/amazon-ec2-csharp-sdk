using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDeleteTransitGatewayMeteringPolicyEntryRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteTransitGatewayMeteringPolicyEntry";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway metering policy containing the entry to delete.
    /// </summary>
    [JsonPropertyName("TransitGatewayMeteringPolicyId")]
    public required string TransitGatewayMeteringPolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rule number of the metering policy entry to delete.
    /// </summary>
    [JsonPropertyName("PolicyRuleNumber")]
    public required int PolicyRuleNumber { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

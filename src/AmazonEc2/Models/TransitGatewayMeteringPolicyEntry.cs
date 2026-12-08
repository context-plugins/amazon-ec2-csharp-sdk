using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayMeteringPolicyEntry
{
    /// <summary>
    /// The rule number of the metering policy entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyRuleNumber")]
    public string? PolicyRuleNumber { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID to which the metered traffic is attributed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MeteredAccount")]
    public MeteredAccountTransitGatewayMeteringPolicyEntry? MeteredAccount { get; init; }

    /// <summary>
    /// The state of the metering policy entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi? State { get; init; }

    /// <summary>
    /// The date and time when the metering policy entry was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The date and time when the metering policy entry update becomes effective.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateEffectiveAt")]
    public DateTimeOffset? UpdateEffectiveAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MeteringPolicyRule")]
    public TransitGatewayMeteringPolicyRule? MeteringPolicyRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ConnectionLogResponseOptions
{
    /// <summary>
    /// Indicates whether client connection logging is enabled for the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The name of the Amazon CloudWatch Logs log group to which connection logging data is published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogGroup")]
    public string? CloudwatchLogGroup { get; init; }

    /// <summary>
    /// The name of the Amazon CloudWatch Logs log stream to which connection logging data is published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogStream")]
    public string? CloudwatchLogStream { get; init; }

    /// <summary>
    /// Specifies whether the authorization policy evaluation context is included in the connection logs for the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAuthorizationPolicyContext")]
    public bool? IncludeAuthorizationPolicyContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

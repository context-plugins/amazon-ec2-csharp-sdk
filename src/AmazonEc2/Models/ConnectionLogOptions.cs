using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ConnectionLogOptions
{
    /// <summary>
    /// Indicates whether connection logging is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The name of the CloudWatch Logs log group. Required if connection logging is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogGroup")]
    public string? CloudwatchLogGroup { get; init; }

    /// <summary>
    /// The name of the CloudWatch Logs log stream to which the connection data is published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogStream")]
    public string? CloudwatchLogStream { get; init; }

    /// <summary>
    /// Specifies whether to include the authorization policy evaluation context in the connection logs for the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAuthorizationPolicyContext")]
    public bool? IncludeAuthorizationPolicyContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

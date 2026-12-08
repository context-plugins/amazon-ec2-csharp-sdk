using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ApplicationStatusReason
{
    /// <summary>
    /// The reason code for the application status check result. Possible values: ResponseCodeMatched – The HTTP status code returned by the health check matched the configured StatusCodeMatcher. ResponseCodeMismatch – The HTTP status code returned by the health check did not match the configured StatusCodeMatcher. ConnectionTimeout – The connection to the target timed out. ResponseTimeout – The health check timed out while waiting for a response from the target. ConnectionRefused – The target refused the health check connection. ConnectionReset – The target reset the health check connection before re
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public string? Code { get; init; }

    /// <summary>
    /// The HTTP status code returned by the health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusCode")]
    public int? StatusCode { get; init; }

    /// <summary>
    /// The protocol used for the health check. Possible values: HTTP and HTTPS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

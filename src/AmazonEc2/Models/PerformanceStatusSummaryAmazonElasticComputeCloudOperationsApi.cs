using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record PerformanceStatusSummaryAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusWithoutSuppressed? Status { get; init; }

    /// <summary>
    /// The date and time when the performance status became impaired.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpairedSince")]
    public DateTimeOffset? ImpairedSince { get; init; }

    /// <summary>
    /// The recommended action to remediate the impaired instance, if one is available. This value is returned only when the instance is impaired.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Remediation")]
    public string? Remediation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

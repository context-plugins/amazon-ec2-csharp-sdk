using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ApplicationStatusSummaryAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusWithoutSuppressed? Status { get; init; }

    /// <summary>
    /// The date and time when the application status became impaired.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpairedSince")]
    public DateTimeOffset? ImpairedSince { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

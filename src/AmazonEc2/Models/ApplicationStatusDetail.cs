using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ApplicationStatusDetail
{
    /// <summary>
    /// The ID of the application status check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationStatusCheckId")]
    public string? ApplicationStatusCheckId { get; init; }

    /// <summary>
    /// The date and time when the check was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CheckUpdateTime")]
    public DateTimeOffset? CheckUpdateTime { get; init; }

    /// <summary>
    /// The aggregation setting for the application status check. When set to included, the result of this check contributes to the instance-level application status. When set to excluded, the check runs independently and does not affect the instance-level status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Aggregation")]
    public Aggregation? Aggregation { get; init; }

    /// <summary>
    /// The status of the individual application status check. Possible values: passed – The check reached its success threshold. failed – The check reached its failure threshold. initializing – The check is initializing or has not reached a success or failure threshold. insufficient-data – The check does not have enough data to determine a result. not-applicable – The check does not apply to the instance. This value reflects the check result and is not affected by aggregation or suppression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusApplicationStatusDetail? Status { get; init; }

    /// <summary>
    /// The date and time of the last status update for this check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusTimeStamp")]
    public DateTimeOffset? StatusTimeStamp { get; init; }

    /// <summary>
    /// The date and time when the current status started for this check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusSince")]
    public DateTimeOffset? StatusSince { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public ApplicationStatusReason? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ApplicationStatus
{
    /// <summary>
    /// The current instance-level application status. This status is derived from application status checks with Aggregation set to included. Possible values: ok – All included checks passed. impaired – At least one included check failed. initializing – At least one included check is initializing, and no included check is impaired. insufficient-data – At least one included check has insufficient data, and no included check is impaired or initializing. not-applicable – No checks with Aggregation set to included apply to the instance. suppressed – Application status reporting is suppressed for the inst
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonElasticComputeCloudOperationsApi? Status { get; init; }

    /// <summary>
    /// The date and time of the last status update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusTimeStamp")]
    public DateTimeOffset? StatusTimeStamp { get; init; }

    /// <summary>
    /// The date and time when the current status started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusSince")]
    public DateTimeOffset? StatusSince { get; init; }

    /// <summary>
    /// The date and time when application status reporting resumes after suppression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResumeAt")]
    public DateTimeOffset? ResumeAt { get; init; }

    /// <summary>
    /// Details about the application status checks for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Details")]
    public IReadOnlyList<ApplicationStatusDetail>? Details { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && StatusTimeStamp.ValueEquals(other.StatusTimeStamp)
            && StatusSince.ValueEquals(other.StatusSince)
            && ResumeAt.ValueEquals(other.ResumeAt)
            && Details.ValueEquals(other.Details)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(StatusTimeStamp);
        hash.AddValue(StatusSince);
        hash.AddValue(ResumeAt);
        hash.AddValue(Details);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

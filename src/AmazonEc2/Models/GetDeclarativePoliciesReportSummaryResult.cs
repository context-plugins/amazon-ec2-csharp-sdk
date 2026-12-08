using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetDeclarativePoliciesReportSummaryResult
{
    /// <summary>
    /// The ID of the report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReportId")]
    public string? ReportId { get; init; }

    /// <summary>
    /// The name of the Amazon S3 bucket where the report is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Bucket")]
    public string? S3Bucket { get; init; }

    /// <summary>
    /// The prefix for your S3 object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Prefix")]
    public string? S3Prefix { get; init; }

    /// <summary>
    /// The root ID, organizational unit ID, or account ID. Format: For root: r-ab12 For OU: ou-ab12-cdef1234 For account: 123456789012
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetId")]
    public string? TargetId { get; init; }

    /// <summary>
    /// The time when the report generation started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time when the report generation ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The total number of accounts associated with the specified targetId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfAccounts")]
    public int? NumberOfAccounts { get; init; }

    /// <summary>
    /// The number of accounts where attributes could not be retrieved in any Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfFailedAccounts")]
    public int? NumberOfFailedAccounts { get; init; }

    /// <summary>
    /// The attributes described in the report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeSummaries")]
    public IReadOnlyList<AttributeSummary>? AttributeSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDeclarativePoliciesReportSummaryResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReportId.ValueEquals(other.ReportId)
            && S3Bucket.ValueEquals(other.S3Bucket)
            && S3Prefix.ValueEquals(other.S3Prefix)
            && TargetId.ValueEquals(other.TargetId)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && NumberOfAccounts.ValueEquals(other.NumberOfAccounts)
            && NumberOfFailedAccounts.ValueEquals(other.NumberOfFailedAccounts)
            && AttributeSummaries.ValueEquals(other.AttributeSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReportId);
        hash.AddValue(S3Bucket);
        hash.AddValue(S3Prefix);
        hash.AddValue(TargetId);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(NumberOfAccounts);
        hash.AddValue(NumberOfFailedAccounts);
        hash.AddValue(AttributeSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AttributeSummary
{
    /// <summary>
    /// The name of the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeName")]
    public string? AttributeName { get; init; }

    /// <summary>
    /// The configuration value that is most frequently observed for the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MostFrequentValue")]
    public string? MostFrequentValue { get; init; }

    /// <summary>
    /// The number of accounts with the same configuration value for the attribute that is most frequently observed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfMatchedAccounts")]
    public int? NumberOfMatchedAccounts { get; init; }

    /// <summary>
    /// The number of accounts with a configuration value different from the most frequently observed value for the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfUnmatchedAccounts")]
    public int? NumberOfUnmatchedAccounts { get; init; }

    /// <summary>
    /// The summary report for each Region for the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionalSummaries")]
    public IReadOnlyList<RegionalSummary>? RegionalSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeName.ValueEquals(other.AttributeName)
            && MostFrequentValue.ValueEquals(other.MostFrequentValue)
            && NumberOfMatchedAccounts.ValueEquals(other.NumberOfMatchedAccounts)
            && NumberOfUnmatchedAccounts.ValueEquals(other.NumberOfUnmatchedAccounts)
            && RegionalSummaries.ValueEquals(other.RegionalSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeName);
        hash.AddValue(MostFrequentValue);
        hash.AddValue(NumberOfMatchedAccounts);
        hash.AddValue(NumberOfUnmatchedAccounts);
        hash.AddValue(RegionalSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

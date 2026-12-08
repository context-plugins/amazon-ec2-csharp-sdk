using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RegionalSummary
{
    /// <summary>
    /// The Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// The number of accounts in the Region with the same configuration value for the attribute that is most frequently observed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfMatchedAccounts")]
    public int? NumberOfMatchedAccounts { get; init; }

    /// <summary>
    /// The number of accounts in the Region with a configuration value different from the most frequently observed value for the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfUnmatchedAccounts")]
    public int? NumberOfUnmatchedAccounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

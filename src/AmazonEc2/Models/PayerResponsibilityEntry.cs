using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record PayerResponsibilityEntry
{
    /// <summary>
    /// The scope of usage/charges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public ScopePayerResponsibilityEntry? Scope { get; init; }

    /// <summary>
    /// The Amazon Web Services account to which the usage is charged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerResponsibilityType")]
    public PayerResponsibilityType? PayerResponsibilityType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

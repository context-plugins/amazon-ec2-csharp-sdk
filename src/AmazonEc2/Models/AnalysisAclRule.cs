using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AnalysisAclRule
{
    /// <summary>
    /// The IPv4 address range, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// Indicates whether the rule is an outbound rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Egress")]
    public bool? Egress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortRange")]
    public PortRange? PortRange { get; init; }

    /// <summary>
    /// The protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    /// <summary>
    /// Indicates whether to allow or deny traffic that matches the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleAction")]
    public string? RuleAction { get; init; }

    /// <summary>
    /// The rule number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleNumber")]
    public int? RuleNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

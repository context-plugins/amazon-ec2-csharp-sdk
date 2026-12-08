using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AnalysisTransitGatewayPolicyTableEntry
{
    /// <summary>
    /// The rule number for the policy table entry. Entries are evaluated in ascending order of rule number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleNumber")]
    public int? RuleNumber { get; init; }

    /// <summary>
    /// The protocol number. A value of -1 means that the entry matches all protocols.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    /// <summary>
    /// The source CIDR block. If this value is not present, the entry matches any source address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCidr")]
    public string? SourceCidr { get; init; }

    /// <summary>
    /// The destination CIDR block. If this value is not present, the entry matches any destination address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidr")]
    public string? DestinationCidr { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePortRange")]
    public PortRange? SourcePortRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPortRange")]
    public PortRange? DestinationPortRange { get; init; }

    /// <summary>
    /// The ID of the transit gateway route table to which the entry routes matching traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetRouteTableId")]
    public string? TargetRouteTableId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

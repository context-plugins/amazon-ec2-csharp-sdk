using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayNatRule
{
    /// <summary>
    /// The rule number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleNumber")]
    public int? RuleNumber { get; init; }

    /// <summary>
    /// The IPv4 CIDR block of the source addresses to translate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MatchSourceCidr")]
    public string? MatchSourceCidr { get; init; }

    /// <summary>
    /// The IPv4 CIDR block that the transit gateway translates the source addresses to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatCidr")]
    public string? NatCidr { get; init; }

    /// <summary>
    /// The state of the NAT gateway rule. The possible values are: pending - The transit gateway is applying a change to the rule. activated - The rule is in effect because NAT gateway support is enabled for the attachment. deactivated - The rule isn't in effect because NAT gateway support is disabled for the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateTransitGatewayNatRule? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

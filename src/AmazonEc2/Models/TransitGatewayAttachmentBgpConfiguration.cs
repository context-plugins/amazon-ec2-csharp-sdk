using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayAttachmentBgpConfiguration
{
    /// <summary>
    /// The transit gateway Autonomous System Number (ASN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAsn")]
    public int? TransitGatewayAsn { get; init; }

    /// <summary>
    /// The peer Autonomous System Number (ASN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAsn")]
    public int? PeerAsn { get; init; }

    /// <summary>
    /// The interior BGP peer IP address for the transit gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAddress")]
    public string? TransitGatewayAddress { get; init; }

    /// <summary>
    /// The interior BGP peer IP address for the appliance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAddress")]
    public string? PeerAddress { get; init; }

    /// <summary>
    /// The BGP status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpStatus")]
    public BgpStatus? BgpStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

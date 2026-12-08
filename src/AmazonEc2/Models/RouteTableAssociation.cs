using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RouteTableAssociation
{
    /// <summary>
    /// Indicates whether this is the main route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Main")]
    public bool? Main { get; init; }

    /// <summary>
    /// The ID of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableAssociationId")]
    public string? RouteTableAssociationId { get; init; }

    /// <summary>
    /// The ID of the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// The ID of the subnet. A subnet ID is not returned for an implicit association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the internet gateway or virtual private gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayId")]
    public string? GatewayId { get; init; }

    /// <summary>
    /// The ID of a public IPv4 pool. A public IPv4 pool is a pool of IPv4 addresses that you've brought to Amazon Web Services with BYOIP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpv4Pool")]
    public string? PublicIpv4Pool { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationState")]
    public RouteTableAssociationState? AssociationState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record TransitGatewayRouteTableRoute
{
    /// <summary>
    /// The CIDR block used for destination matches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidr")]
    public string? DestinationCidr { get; init; }

    /// <summary>
    /// The state of the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The route origin. The following are the possible values: static propagated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteOrigin")]
    public string? RouteOrigin { get; init; }

    /// <summary>
    /// The ID of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListId")]
    public string? PrefixListId { get; init; }

    /// <summary>
    /// The ID of the route attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The ID of the resource for the route attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The resource type for the route attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record RouteServerRouteInstallationDetail
{
    /// <summary>
    /// The ID of the route table where the route is being installed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    /// <summary>
    /// The current installation status of the route in the route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteInstallationStatus")]
    public RouteInstallationStatus? RouteInstallationStatus { get; init; }

    /// <summary>
    /// The reason for the current installation status of the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteInstallationStatusReason")]
    public string? RouteInstallationStatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

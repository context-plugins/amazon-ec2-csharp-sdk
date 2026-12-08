using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateTransitGatewayPrefixListReferenceRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateTransitGatewayPrefixListReference";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway route table.
    /// </summary>
    [JsonPropertyName("TransitGatewayRouteTableId")]
    public required string TransitGatewayRouteTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the prefix list that is used for destination matches.
    /// </summary>
    [JsonPropertyName("PrefixListId")]
    public required string PrefixListId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the attachment to which traffic is routed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public string? TransitGatewayAttachmentId { get; init; }

    /// <summary>
    /// Indicates whether to drop traffic that matches this route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Blackhole")]
    public bool? Blackhole { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
